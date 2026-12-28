namespace MeCom.Features.Payments.CreatePayment;

public sealed record CreatePaymentRequest(
    long AmountCents,
    string Currency = "EUR",
    string? IdempotencyKey = null
);

public sealed record PaymentResponse(
    Guid Id,
    Guid OrderId,
    long AmountCents,
    string Currency,
    PaymentStatus Status,
    DateTimeOffset CreatedAt
);

public sealed class CreatePaymentHandler(MeComDbContext db)
{
    public async Task<Result<PaymentResponse>> HandleAsync(
        Guid orderId,
        CreatePaymentRequest request,
        CancellationToken ct)
    {
        var existing = await db.Payments
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.OrderId == orderId && p.IdempotencyKey == request.IdempotencyKey, ct);

        if (existing is not null)
        {
            return Result.Ok(MapToResponse(existing));
        }

        var orderExists = await db.Orders.AnyAsync(o => o.Id == orderId, ct);
        if (!orderExists)
        {
            return Result.Fail($"Order '{orderId}' was not found.");
        }

        var payment = new Payment
        {
            OrderId = orderId,
            AmountCents = request.AmountCents,
            Currency = request.Currency.Trim().ToUpperInvariant(),
            Status = PaymentStatus.Paid,
            IdempotencyKey = request.IdempotencyKey!
        };

        db.Payments.Add(payment);
        await db.SaveChangesAsync(ct);

        return Result.Ok(MapToResponse(payment));
    }

    private static PaymentResponse MapToResponse(Payment payment) =>
        new(payment.Id, payment.OrderId, payment.AmountCents, payment.Currency, payment.Status, payment.CreatedAt);
}
