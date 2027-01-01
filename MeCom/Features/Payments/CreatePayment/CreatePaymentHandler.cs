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

        var order = await db.Orders.FirstOrDefaultAsync(o => o.Id == orderId, ct);
        if (order is null)
            return Result.Fail(new NotFoundError("Order", orderId));
        if (order.Status == OrderStatus.Paid)
            return Result.Fail(new ConflictError($"Order '{orderId}' is already paid."));
        if (order.Status == OrderStatus.Cancelled)
            return Result.Fail(new ConflictError("Cannot pay for a cancelled order."));

        var payment = new Payment
        {
            OrderId = orderId,
            AmountCents = request.AmountCents,
            Currency = request.Currency.Trim().ToUpperInvariant(),
            Status = PaymentStatus.Paid
        };

        order.Status = OrderStatus.Paid;
        order.ExpiresAt = null;
        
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
