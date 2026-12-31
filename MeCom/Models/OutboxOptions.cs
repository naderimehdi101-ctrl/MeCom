public sealed class OutboxOptions
{
    public const string SectionName = "Outbox";

    [Range(1, 200)] public int BatchSize { get; init; } = 20;

    [Range(1, 20)] public int MaxRetries { get; init; } = 5;

    [Range(1, 60)] public int PollIntervalSeconds { get; init; } = 5;
}
