namespace MeCom.BackgroundServices;

public interface IOutboxDispatcher
{
    Task DispatchAsync(
        OutboxMessage message,
        CancellationToken ct);
}

public sealed class OutboxDispatcher(
    ILogger<OutboxDispatcher> logger) : IOutboxDispatcher
{
    public Task DispatchAsync(
        OutboxMessage message,
        CancellationToken ct)
    {
       switch (message.Type)
        {
            case OutboxOrderEventTypes.OrderExpired:
                logger.LogInformation("Dispatching OrderExpired: {Payload}", message.PayloadJson);
                break;

            case OutboxOrderEventTypes.OrderCreated:
                logger.LogInformation("Dispatching OrderCreated: {Payload}", message.PayloadJson);
                break;

            default:
                logger.LogWarning("Unknown outbox event type: {Type}", message.Type);
                break;
        }
        return Task.CompletedTask;
    }    
}    

public sealed class OutboxProcessorWorker(
    IServiceScopeFactory scopeFactory,
    IOptions<OutboxOptions> outboxOptions,
    ILogger<OutboxMessage> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(outboxOptions.Value.PollIntervalSeconds));

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await ProcessBatchAsync(stoppingToken);
            }
            catch(OperationCanceledException) 
                when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch(Exception ex)
            {
                logger.LogError(ex, "Outbox worker loop failed!");
            }
             
             await timer.WaitForNextTickAsync(stoppingToken);   
        }
    }

    private async Task ProcessBatchAsync(CancellationToken ct)
    {
        using var scope = scopeFactory.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<MeComDbContext>();
        var dispatcher = scope.ServiceProvider.GetRequiredService<IOutboxDispatcher>();

        var messages = await dbContext.OutboxMessages
            .Where(x => x.ProcessedAt == null && x.RetryCount < outboxOptions.Value.MaxRetries)
            .OrderBy(x => x.OccurredAt)
            .Take(outboxOptions.Value.BatchSize)
            .ToListAsync(ct);
            
        if(messages.Count == 0)
            return;
            
        foreach(var message in messages)
        {
            try
            {
                logger.LogInformation("Dispatching {Type} {ID}", message.Type, message.Id);

                await dispatcher.DispatchAsync(message, ct);
                message.ProcessedAt = DateTimeOffset.UtcNow;
                message.LastError = null;
            }
            catch(Exception ex)
            {
                message.RetryCount++;
                message.LastError = ex.Message[..Math.Min(ex.Message.Length, 1000)];
                
                logger.LogWarning
                    (ex, "Outbox message {Id} failed (attempt {Retry})", message.Id, message.RetryCount);
            }
        }    
        
        await dbContext.SaveChangesAsync(ct);
    }
}
