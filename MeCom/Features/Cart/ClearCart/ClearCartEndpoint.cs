namespace MeCom.Features.Cart.ClearCart;

public sealed class ClearCartEndpoint : IEndpoint
{
    public static void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapDelete("/carts/{cartId:guid}/items", async (
            Guid cartId,
            ClearCartHandler handler,
            IOutputCacheStore cache,
            CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(cartId, ct);
            if (result.IsFailed)
                return result.ToProblemDetails();
                
            await cache.EvictByTagAsync(CacheTags.Carts, ct);

            return Results.NoContent();
        })
        .WithTags("Cart");
    }
}
