namespace MeCom.Features.Payments.GetPaymentsByOrder;

public sealed record GetPaymentsByOrderItemResponse(
    Guid Id,
    long AmountCents,
    string Currency,
    PaymentStatus Status,
    string? ProviderReference,
    DateTimeOffset CreatedAt
);

public sealed class GetPaymentsByOrderHandler(MeComDbContext db)
{
    public async Task<Result<IReadOnlyList<GetPaymentsByOrderItemResponse>>> HandleAsync(
        Guid orderId,
        CancellationToken ct = default)
    {
        var orderExists = await db.Orders
            .AsNoTracking()
            .AnyAsync(o => o.Id == orderId, ct);

        if (!orderExists)
            return Result.Fail<IReadOnlyList<GetPaymentsByOrderItemResponse>>(
                new NotFoundError("Order", orderId));

        var payments = await db.Payments
            .AsNoTracking()
            .Where(p => p.OrderId == orderId)
            .OrderByDescending(p => p.CreatedAt)
            .Select(p => new GetPaymentsByOrderItemResponse(
                p.Id,
                p.AmountCents,
                p.Currency,
                p.Status,
                p.ProviderReference,
                p.CreatedAt))
            .ToListAsync(ct);

        return Result.Ok<IReadOnlyList<GetPaymentsByOrderItemResponse>>(payments);
    }
}
