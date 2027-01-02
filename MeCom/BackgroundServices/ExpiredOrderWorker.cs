using System.Text.Json;

namespace MeCom.BackgroundServices;


public sealed class ExpiredOrderWorker(
    IServiceScopeFactory scopeFactory,
    ILogger<ExpiredOrderWorker> logger) : BackgroundService
{
    private const int BatchSize = 20;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(15));

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await ExpiresOrderAsync(stoppingToken);
            }
            catch (OperationCanceledException)
                when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Expire order worker failed!");
            }

            await timer.WaitForNextTickAsync(stoppingToken);
        }
    }

    private async Task ExpiresOrderAsync(CancellationToken ct)
    {
        using var scope = scopeFactory.CreateScope();

        var dbContext = scope.ServiceProvider.GetRequiredService<MeComDbContext>();

        var now = TimeProvider.System.GetUtcNow().UtcDateTime;

        var orders = await dbContext.Orders
            .Include(x => x.Items)
            .ThenInclude(x => x.Product)
            .Where(x => x.Status == OrderStatus.Pending && x.ExpiresAt <= now)
            .OrderBy(x => x.ExpiresAt)
            .Take(BatchSize)
            .ToListAsync(ct);

        if (orders.Count == 0)
            return;

        await using var transaction = await dbContext.Database.BeginTransactionAsync(ct);

        foreach (var order in orders)
        {
            order.Status = OrderStatus.Cancelled;
            order.ExpiresAt = null;

            dbContext.OutboxMessages.Add(new OutboxMessage
            {
                Id = Guid.NewGuid(),
                Type = OutboxEventTypes.OrderExpired,
                PayloadJson = JsonSerializer.Serialize(new { order.Id, order.UserId, ExpiredAt = now }),
                OccurredAt = now,
                RetryCount = 0
            });


            foreach (var items in order.Items)
            {
                if (items.Product is not null)
                    items.Product.StockQuantity += items.Quantity;
            }
        }
        try
        {
            await dbContext.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);
        }
        catch(DbUpdateConcurrencyException ex)
        {
            logger.LogWarning(ex, "Concurrency conflict while expiring order batch; retrying on next tick.");
        }
    }
}
