namespace MeCom.Features.Cart.AddCart;

public sealed class AddCartEndpoint : IEndpoint
{
    public static void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/carts", async (
            AddCartRequest request,
            AddCartHandler handler,
            IOutputCacheStore cache,
            CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(request, ct);
            if (result.IsFailed)
                return result.ToProblemDetails();
                
            await cache.EvictByTagAsync(CacheTags.Carts, ct);    

            return Results.Created($"/carts/{result.Value.Id}", result.Value);
        })
        .AddEndpointFilter<ValidationFilter<AddCartRequest>>()
        .AddEndpointFilter<IdempotencyFilter>()
        .WithTags("Cart");
    }
}
