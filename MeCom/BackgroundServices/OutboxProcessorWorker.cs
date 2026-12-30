namespace MeCom.BackgroundServices;

public sealed class OutboxProcessorWorker(
    IServiceScopeFactory scopeFactory,
    ILogger<OutboxMessage> logger) : BackgroundService
{
    private const int BatchSize = 20;
    private const int MaxRetries = 5;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(5));

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await processba
            }
        }
    }

    private async Task ProcessBatchAsync(CancellationToken ct)
    {
        using var scope = scopeFactory.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<MeComDbContext>();

        var messages =  dbContext.OutboxMessages
            .Where(x => x.ProcessedAt == null && x.RetryCount < MaxRetries)
            .OrderBy(x => x.OccurredAt)
            .Take(BatchSize)
            .ToListAsync(ct);
    }
}

