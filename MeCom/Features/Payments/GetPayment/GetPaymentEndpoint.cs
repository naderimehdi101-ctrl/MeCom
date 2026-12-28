namespace MeCom.Features.Payments.GetPayment;

public sealed class GetPaymentEndpoint : IEndpoint
{
    public static void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("/payments/{paymentId:guid}", async (
            Guid paymentId,
            GetPaymentHandler handler,
            CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(paymentId, ct);
            if (result.IsFailed)
                return result.ToProblemDetails();

            return Results.Ok(result.Value);
        })
        .CacheOutput(CachePolicies.Payments)
        .RequireRateLimiting(RateLimitingPolicies.ApiStandard)
        .WithTags("Payments");
    }
}
