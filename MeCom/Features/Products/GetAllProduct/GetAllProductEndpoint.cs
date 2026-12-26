namespace MeCom.Features.Products.GetAllProducts;

public sealed class GetAllProductsEndpoint : IEndpoint
{
    public static void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("/products", async (
            [AsParameters] PaginationQuery query,
            GetAllProductsHandler handler,
            CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(query, ct);
            if (result.IsFailed)
                return result.ToProblemDetails();

            return Results.Ok(result.Value);
        })
        .CacheOutput(CachePolicies.Products)
        .RequireRateLimiting(RateLimitingPolicies.ApiStandard)
        .WithTags("Products");
    }
}