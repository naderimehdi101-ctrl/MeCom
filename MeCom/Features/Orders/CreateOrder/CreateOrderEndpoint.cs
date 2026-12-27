namespace MeCom.Features.Orders.CreateOrder;

public sealed class CreateOrderEndpoint : IEndpoint
{
    public static void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/orders", async (
            CreateOrderRequest request,
            CreateOrderHandler handler,
            IOutputCacheStore cache,
            CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(request, ct);
            if (result.IsFailed)
                return result.ToProblemDetails();
                
            await cache.EvictByTagAsync(CacheTags.Orders, ct);    

            return Results.Created($"/orders/{result.Value.Id}", result.Value);
        })
        .AddEndpointFilter<ValidationFilter<CreateOrderRequest>>()
        .AddEndpointFilter<IdempotencyFilter>()
        .WithTags("Orders");
    }
}
