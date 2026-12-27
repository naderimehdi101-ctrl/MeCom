namespace MeCom.Features.Orders.CancelOrder;

public sealed class CancelOrderEndpoint : IEndpoint
{
    public static void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/orders/{orderId:guid}/cancel", async (
            Guid orderId,
            CancelOrderHandler handler,
            IOutputCacheStore cache,
            CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(orderId, ct);
            if (result.IsFailed)
                return result.ToProblemDetails();
                
            await cache.EvictByTagAsync(CacheTags.Orders, ct);    

            return Results.NoContent();
        })
        .WithTags("Orders");
    }
}
