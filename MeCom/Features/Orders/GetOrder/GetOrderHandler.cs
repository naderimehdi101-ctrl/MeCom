namespace MeCom.Features.Orders.GetOrder;

public sealed record GetOrderItemResponse(
    Guid Id,
    Guid ProductId,
    string ProductName,
    long UnitPriceCents,
    string Currency,
    int Quantity,
    long LineTotalCents
);

public sealed record GetOrderResponse(
    Guid Id,
    Guid UserId,
    DateTimeOffset CreatedAt,
    OrderStatus Status,
    IReadOnlyList<GetOrderItemResponse> Items,
    long TotalCents
);

public sealed class GetOrderHandler(MeComDbContext db)
{
    public async Task<Result<GetOrderResponse>> HandleAsync(
        Guid orderId,
        CancellationToken ct = default)
    {
        var order = await db.Orders
            .AsNoTracking()
            .Where(o => o.Id == orderId)
            .Select(o => new GetOrderResponse(
                o.Id,
                o.UserId,
                o.CreatedAt,
                o.Status,
                o.Items.Select(i => new GetOrderItemResponse(
                    i.Id,
                    i.ProductId,
                    i.ProductName,
                    i.UnitPriceCents,
                    i.Currency,
                    i.Quantity,
                    i.UnitPriceCents * i.Quantity)).ToList(),
                o.TotalCents))
            .FirstOrDefaultAsync(ct);

        if (order is null)
            return Result.Fail<GetOrderResponse>(new NotFoundError("Order", orderId));

        return Result.Ok(order);
    }
}
