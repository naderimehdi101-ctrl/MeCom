namespace MeCom.Models;

public sealed class OutboxMessage
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Type { get; set; } = string.Empty;
    public string PayloadJson { get; set; } = string.Empty;
    public DateTimeOffset OccurredAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? ProcessedAt { get; set; }
    public int RetryCount { get; set; }
    public string? LastError { get; set; }
}

public static class OutboxOrderEventTypes
{
    public const string OrderCreated = "OrderCreated.v1";
    public const string OrderCancelled = "OrderCancelled.v1";
    public const string OrderExpired = "OrderExpired.v1";
}

public static class OutboxPaymentEventTypes
{
    public const string PaymentPaid = "PaymentPaid.v1";
    public const string PaymentRefunded = "PaymentRefunded.v1";
}