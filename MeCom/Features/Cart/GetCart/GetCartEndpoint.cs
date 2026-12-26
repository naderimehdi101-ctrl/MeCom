namespace MeCom.Features.Cart.GetCart;

public sealed class GetCartEndpoint : IEndpoint
{
    public static void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("/carts/{cartId:guid}", async (
            Guid cartId,
            GetCartHandler handler,
            CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(cartId, ct);
            if (result.IsFailed)
                return result.ToProblemDetails();

            return Results.Ok(result.Value);
        })
        .CacheOutput(CachePolicies.Carts)
        .RequireRateLimiting(RateLimitingPolicies.ApiStandard)
        .WithTags("Cart");
    }
}
