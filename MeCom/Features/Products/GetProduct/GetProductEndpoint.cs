namespace MeCom.Features.Products.GetProduct;

public sealed class GetProductEndpoint : IEndpoint
{
    public static void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("/products/{id:guid}", async (
            Guid id,
            GetProductHandler handler,
            CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(id, ct);
            if (result.IsFailed)
                return result.ToProblemDetails();

            return Results.Ok(result.Value);
        })
        .CacheOutput(CachePolicies.Products)
        .RequireRateLimiting(RateLimitingPolicies.ApiStandard)
        .WithTags("Products");
    }
}