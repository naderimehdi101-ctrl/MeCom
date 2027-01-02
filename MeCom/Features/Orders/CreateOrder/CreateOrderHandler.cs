using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Build.Framework;

namespace MeCom.Features.Orders.CreateOrder;

public sealed record CreateOrderRequest(Guid CartId);

public sealed record OrderItemResponse(
    Guid Id,
    Guid ProductId,
    string ProductName,
    long UnitPriceCents,
    string Currency,
    int Quantity,
    long LineTotalCents
);

public sealed record CreateOrderResponse(
    Guid Id,
    Guid UserId,
    DateTimeOffset CreatedAt,
    IReadOnlyList<OrderItemResponse> Items,
    long TotalCents
);

public sealed record OrderCreatedEvent(
    Guid OrderId,
    Guid UserId,
    long TotalCents,
    DateTimeOffset CreatedAt);


public sealed class CreateOrderHandler(MeComDbContext db)
{
    public async Task<Result<CreateOrderResponse>> HandleAsync(
        CreateOrderRequest request,
        CancellationToken ct = default)
    {
        var cart = await db.Carts
            .Include(c => c.Items)
                .ThenInclude(i => i.Product)
            .AsSplitQuery()
            .FirstOrDefaultAsync(c => c.Id == request.CartId, ct);

        if (cart is null)
            return Result.Fail<CreateOrderResponse>(new NotFoundError("Cart", request.CartId));

        if (cart.Items.Count == 0)
            return Result.Fail<CreateOrderResponse>(new ConflictError("Cart is empty."));

        foreach (var item in cart.Items)
        {
            if (item.Quantity > item.Product.StockQuantity)
                return Result.Fail<CreateOrderResponse>(
                    new ConflictError($"Insufficient stock for product '{item.ProductId}'."));
        }

        await using var transaction = await db.Database.BeginTransactionAsync(ct);

        var order = new Order
        {
            Id = Guid.NewGuid(),
            UserId = cart.UserId,
            CreatedAt = DateTimeOffset.UtcNow,
            Items = cart.Items.Select(i => new OrderItem
            {
                Id = Guid.NewGuid(),
                ProductId = i.ProductId,
                ProductName = i.Product.Name,
                UnitPriceCents = i.Product.PriceCents,
                Currency = i.Product.Currency,
                Quantity = i.Quantity
            }).ToList()
        };

        order.TotalCents = order.Items.Sum(i => i.UnitPriceCents * i.Quantity);
        order.Status = OrderStatus.Pending;
        order.ExpiresAt = order.CreatedAt.AddMinutes(15);

        foreach (var item in cart.Items)
        {
            item.Product.StockQuantity -= item.Quantity;
            item.Product.Version++;
        }

        var outboxEvent = new OrderCreatedEvent(
           order.Id,
           order.UserId,
           order.TotalCents,
           order.CreatedAt);

        var outboxMessage = new OutboxMessage
        {
            Id = Guid.NewGuid(),
            Type = OutboxOrderEventTypes.OrderCreated,
            PayloadJson = JsonSerializer.Serialize(outboxEvent),
            OccurredAt = order.CreatedAt,
            RetryCount = 0
        };

        db.Orders.Add(order);
        db.CartItems.RemoveRange(cart.Items);
        db.OutboxMessages.Add(outboxMessage);

        await db.SaveChangesAsync(ct);
        await transaction.CommitAsync(ct);

        var responseItems = order.Items
            .Select(i => new OrderItemResponse(
                i.Id,
                i.ProductId,
                i.ProductName,
                i.UnitPriceCents,
                i.Currency,
                i.Quantity,
                LineTotalCents: i.UnitPriceCents * i.Quantity))
            .ToList();

        return Result.Ok(new CreateOrderResponse(
            order.Id,
            order.UserId,
            order.CreatedAt,
            responseItems,
            order.TotalCents));
    }
}

public sealed class CreateOrderValidator : AbstractValidator<CreateOrderRequest>
{
    public CreateOrderValidator()
    {
        RuleFor(x => x.CartId).ValidCartId();
    }
}
