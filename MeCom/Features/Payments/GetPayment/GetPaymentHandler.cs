namespace MeCom.Features.Payments.GetPayment;

public sealed record GetPaymentResponse(
    Guid Id,
    Guid OrderId,
    long AmountCents,
    string Currency,
    PaymentStatus Status,
    string? ProviderReference,
    DateTimeOffset CreatedAt
);

public sealed class GetPaymentHandler(MeComDbContext db)
{
    public async Task<Result<GetPaymentResponse>> HandleAsync(
        Guid paymentId,
        CancellationToken ct = default)
    {
        var payment = await db.Payments
            .AsNoTracking()
            .Where(p => p.Id == paymentId)
            .Select(p => new GetPaymentResponse(
                p.Id,
                p.OrderId,
                p.AmountCents,
                p.Currency,
                p.Status,
                p.ProviderReference,
                p.CreatedAt))
            .FirstOrDefaultAsync(ct);

        if (payment is null)
            return Result.Fail<GetPaymentResponse>(new NotFoundError("Payment", paymentId));

        return Result.Ok(payment);
    }
}
