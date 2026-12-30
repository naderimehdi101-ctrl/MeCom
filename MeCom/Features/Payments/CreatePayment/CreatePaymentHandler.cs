namespace MeCom.Features.Payments.CreatePayment;

public sealed record CreatePaymentRequest(
    long AmountCents,
    string Currency = "EUR"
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
            .FirstOrDefaultAsync(p => p.OrderId == orderId, ct);

        var orderExists = await db.Orders.AnyAsync(o => o.Id == orderId, ct);
        if (!orderExists)
        {
            return Result.Fail(new NotFoundError("Order", orderId));
        }

        var payment = new Payment
        {
            OrderId = orderId,
            AmountCents = request.AmountCents,
            Currency = request.Currency.Trim().ToUpperInvariant(),
            Status = PaymentStatus.Paid
        };

        db.Payments.Add(payment);
        await db.SaveChangesAsync(ct);

        return Result.Ok(new PaymentResponse(
            payment.Id,
            payment.OrderId,
            payment.AmountCents,
            payment.Currency,
            payment.Status,
            payment.CreatedAt
        ));
    }
}

public sealed class CreatePaymentValidator : AbstractValidator<CreatePaymentRequest>
{
    public CreatePaymentValidator()
    {
        RuleFor(x => x.AmountCents).ValidAmountCents();
        RuleFor(x => x.Currency).ValidPaymentCurrency();
    }
}
