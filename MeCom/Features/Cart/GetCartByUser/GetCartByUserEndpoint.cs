namespace MeCom.Features.Cart.GetCartByUser;

public sealed class GetCartByUserEndpoint : IEndpoint
{
    public static void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("/users/{userId:guid}/cart", async (
            Guid userId,
            GetCartByUserHandler handler,
            CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(userId, ct);
            if (result.IsFailed)
                return result.ToProblemDetails();

            return Results.Ok(result.Value);
        })
        .CacheOutput(CachePolicies.Carts)
        .RequireRateLimiting(RateLimitingPolicies.ApiStandard)
        .WithTags("Cart");
    }
}
