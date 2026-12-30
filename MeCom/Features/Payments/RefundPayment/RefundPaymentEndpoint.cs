namespace MeCom.Features.Payments.RefundPayment;

public sealed class RefundPaymentEndpoint : IEndpoint
{
    public static void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/payments/{paymentId:guid}/refund", async (
            Guid paymentId,
            RefundPaymentHandler handler,
            IOutputCacheStore cache,
            CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(paymentId, ct);
            if (result.IsFailed)
                return result.ToProblemDetails();

            await cache.EvictByTagAsync(CacheTags.Payments, ct);

            return Results.Ok(result.Value);
        })
        .RequireAuthorization(Role.Admin.ToString())
        .AddEndpointFilter<IdempotencyFilter>()
        .RequireRateLimiting(RateLimitingPolicies.ApiStandard)
        .WithTags("Payments");
    }
}
