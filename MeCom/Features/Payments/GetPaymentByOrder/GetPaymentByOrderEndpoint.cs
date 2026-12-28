namespace MeCom.Features.Payments.GetPaymentsByOrder;

public sealed class GetPaymentsByOrderEndpoint : IEndpoint
{
    public static void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("/orders/{orderId:guid}/payments", async (
            Guid orderId,
            GetPaymentsByOrderHandler handler,
            CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(orderId, ct);
            if (result.IsFailed)
                return result.ToProblemDetails();

            return Results.Ok(result.Value);
        })
        .CacheOutput(CachePolicies.Payments)
        .RequireRateLimiting(RateLimitingPolicies.ApiStandard)
        .WithTags("Payments");
    }
}
