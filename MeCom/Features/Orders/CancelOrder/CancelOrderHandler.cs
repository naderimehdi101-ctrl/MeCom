using System.Text.Json;

namespace MeCom.Features.Orders.CancelOrder;

public sealed class CancelOrderHandler(MeComDbContext db)
{
    public async Task<Result> HandleAsync(
        Guid orderId,
        CancellationToken ct = default)
    {
        var now = DateTimeOffset.UtcNow;

        var order = await db.Orders
            .Include(o => o.Items)
            .ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(o => o.Id == orderId, ct);

        if (order is null)
            return Result.Fail(new NotFoundError("Order", orderId));

        if (order.Status is OrderStatus.Shipped or OrderStatus.Delivered)
            return Result.Fail(new ConflictError($"Cannot cancel an order with status '{order.Status}'."));

        if (order.Status == OrderStatus.Cancelled)
            return Result.Fail(new ConflictError("Order is already cancelled."));

        if (order.Status == OrderStatus.Expired)
            return Result.Fail(new ConflictError("Order has been expired."));

        await using var transaction = await db.Database.BeginTransactionAsync(ct);

        order.Status = OrderStatus.Cancelled;
        order.ExpiresAt = null;

        db.OutboxMessages.Add(new OutboxMessage
        {
            Id = Guid.NewGuid(),
            Type = OutboxOrderEventTypes.OrderCancelled,
            PayloadJson = JsonSerializer.Serialize(new { order.Id, order.UserId }),
            OccurredAt = now,
            RetryCount = 0
        });

        foreach (var item in order.Items)
        {
            if(item.Product is not null)
                item.Product.StockQuantity += item.Quantity;
        }

        await db.SaveChangesAsync(ct);
        await transaction.CommitAsync(ct);

        return Result.Ok();
    }
}
