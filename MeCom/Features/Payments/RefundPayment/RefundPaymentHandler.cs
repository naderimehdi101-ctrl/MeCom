using System.Text.Json;
using Microsoft.AspNetCore.SignalR.Protocol;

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
        var now = DateTimeOffset.UtcNow;
        
        var payment = await db.Payments
            .FindAsync([paymentId], ct);

        if (payment is null)
            return Result.Fail<RefundPaymentResponse>(new NotFoundError("Payment", paymentId));

        if (payment.Status == PaymentStatus.Refunded)
            return Result.Fail<RefundPaymentResponse>(
                new ConflictError($"Payment '{paymentId}' is already refunded."));

        if (payment.Status != PaymentStatus.Paid)
            return Result.Fail<RefundPaymentResponse>(
                new ConflictError($"Only paid payments can be refunded. Current status: '{payment.Status}'."));

        var order = await db.Orders
            .Include(x => x.Items)
            .ThenInclude(x => x.Product)
            .FirstOrDefaultAsync(x => x.Id == payment.OrderId, ct);

        if(order is null)
            return Result.Fail<RefundPaymentResponse>(new NotFoundError("Order", payment.OrderId));

        order.Status = OrderStatus.Refunded;
        order.ExpiresAt = null;

        foreach(var item in order.Items)
        {
            if(item.Product is not null && item.Quantity > 0)
                item.Product.StockQuantity += item.Quantity;
        }

        db.OutboxMessages.Add(new OutboxMessage
        {
            Id = Guid.NewGuid(),
            Type = OutboxPaymentEventTypes.PaymentRefunded,
            PayloadJson = JsonSerializer.Serialize(new { payment.Id, payment.OrderId }),
            OccurredAt = now,
            RetryCount = 0
        });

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
