namespace MeCom.Features.Orders.GetOrder;

public sealed class GetOrderEndpoint : IEndpoint
{
    public static void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("/orders/{orderId:guid}", async (
            Guid orderId,
            GetOrderHandler handler,
            CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(orderId, ct);
            if (result.IsFailed)
                return result.ToProblemDetails();

            return Results.Ok(result.Value);
        })
        .CacheOutput(CachePolicies.Orders)
        .RequireRateLimiting(RateLimitingPolicies.ApiStandard)
        .WithTags("Orders");
    }
}
