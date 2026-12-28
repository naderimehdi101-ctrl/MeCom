namespace MeCom.Features.Payments.CreatePayment;

public sealed class CreatePaymentEndpoint : IEndpoint
{
    public static void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/orders/{orderId:guid}/payments", async (
                Guid orderId,
                CreatePaymentRequest request,
                CreatePaymentHandler handler,
                HttpContext httpContext,
                IOutputCacheStore cache,
                CancellationToken ct) =>
            {
                var result = await handler.HandleAsync(orderId, request, ct);
                if(result.IsFailed)
                    return result.ToProblemDetails();

                await cache.EvictByTagAsync(CachePolicies.Payments, ct);  

                return Results.Created($"/orders/{orderId:guiod}/payments/{result.Value.Id}", result.Value);    
            })
            .AddEndpointFilter<ValidationFilter<CreatePaymentRequest>>()
            .AddEndpointFilter<IdempotencyFilter>()
            .WithTags("Payments");
    }
}
