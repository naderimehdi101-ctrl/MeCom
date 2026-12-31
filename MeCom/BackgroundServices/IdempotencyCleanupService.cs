namespace MeCom.BackgroundServices;

public class IdempotencyCleanupService(
    IServiceScopeFactory scopeFactory,
    ILogger<IdempotencyCleanupService> logger) : BackgroundService
{
    private readonly TimeSpan _interval = TimeSpan.FromHours(1);
    private readonly TimeSpan _retentionPeriod = TimeSpan.FromHours(24);

    protected override async Task ExecuteAsync(CancellationToken ct)
    {
        logger.LogInformation("IdempotencyCleanupService started.");

        using var timer = new PeriodicTimer(_interval);

        try
        {
            while (await timer.WaitForNextTickAsync(ct))
            {
                await CleanupExpiredRecordsAsync(ct);
            }
        }
        catch (OperationCanceledException)
        {
            logger.LogInformation("IdempotencyCleanupService is stopping.");
        }
    }

    public async Task CleanupExpiredRecordsAsync(CancellationToken ct)
    {
        try
        {
            await using var scope = scopeFactory.CreateAsyncScope();
            var db = scope.ServiceProvider.GetRequiredService<MeComDbContext>();

            var cutoff = DateTime.UtcNow - _retentionPeriod;

            var deletedCount = await db.IdempotencyRecords
                .Where(r => r.ExpiresAt < cutoff)
                .ExecuteDeleteAsync(ct);

            if (deletedCount > 0)
            {
                logger.LogInformation("Deleted {Count} expired idempotency records.", deletedCount);
            }
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger.LogError(ex, "An error occurred while cleaning up idempotency records.");
        }
    }
}