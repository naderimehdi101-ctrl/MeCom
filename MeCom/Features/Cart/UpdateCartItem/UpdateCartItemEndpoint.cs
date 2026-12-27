namespace MeCom.Features.Cart.UpdateCartItem;

public sealed class UpdateCartItemEndpoint : IEndpoint
{
    public static void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPut("/carts/{cartId:guid}/items/{itemId:guid}", async (
            Guid cartId,
            Guid itemId,
            UpdateCartItemRequest request,
            UpdateCartItemHandler handler,
            IOutputCacheStore cache,
            CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(cartId, itemId, request, ct);
            if (result.IsFailed)
                return result.ToProblemDetails();
                
            await cache.EvictByTagAsync(CacheTags.Carts, ct);    

            return Results.Ok(result.Value);
        })
        .AddEndpointFilter<ValidationFilter<UpdateCartItemRequest>>()
        .WithTags("Cart");
    }
}
