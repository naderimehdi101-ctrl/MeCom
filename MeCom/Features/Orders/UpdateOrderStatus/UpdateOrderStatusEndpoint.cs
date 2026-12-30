namespace MeCom.Features.Orders.UpdateOrderStatus;

public sealed class UpdateOrderStatusEndpoint : IEndpoint
{
    public static void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPatch("/orders/{orderId:guid}/status", async (
            Guid orderId,
            UpdateOrderStatusRequest request,
            UpdateOrderStatusHandler handler,
            IOutputCacheStore cache,
            CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(orderId, request, ct);
            if (result.IsFailed)
                return result.ToProblemDetails();
                
            await cache.EvictByTagAsync(CacheTags.Orders, ct);    

            return Results.Ok(result.Value);
        })
        .RequireAuthorization(Role.Admin.ToString())
        .AddEndpointFilter<ValidationFilter<UpdateOrderStatusRequest>>()
        .WithTags("Orders");
    }
}
