namespace MeCom.Features.Payments.RefundPayment;

public sealed record RefundPaymentResponse(
    Guid Id,
    Guid OrderId,
    long AmountCents,
    string Currency,
    PaymentStatus Status,
    DateTimeOffset CreatedAt
);

public sealed class RefundPaymentHandler(MeComDbContext db)
{
    public async Task<Result<RefundPaymentResponse>> HandleAsync(
        Guid paymentId,
        CancellationToken ct = default)
    {
        var payment = await db.Payments
            .FirstOrDefaultAsync(p => p.Id == paymentId, ct);

        if (payment is null)
            return Result.Fail<RefundPaymentResponse>(new NotFoundError("Payment", paymentId));

        if (payment.Status == PaymentStatus.Refunded)
            return Result.Fail<RefundPaymentResponse>(
                new ConflictError($"Payment '{paymentId}' is already refunded."));

        if (payment.Status != PaymentStatus.Paid)
            return Result.Fail<RefundPaymentResponse>(
                new ConflictError($"Only paid payments can be refunded. Current status: '{payment.Status}'."));

        payment.Status = PaymentStatus.Refunded;
        await db.SaveChangesAsync(ct);

        return Result.Ok(new RefundPaymentResponse(
            payment.Id,
            payment.OrderId,
            payment.AmountCents,
            payment.Currency,
            payment.Status,
            payment.CreatedAt));
    }
}
