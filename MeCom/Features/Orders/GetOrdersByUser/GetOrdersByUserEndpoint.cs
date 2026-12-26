using MeCom.Helpers;

namespace MeCom.Features.Orders.GetOrdersByUser;

public sealed class GetOrdersByUserEndpoint : IEndpoint
{
    public static void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("/users/{userId:guid}/orders", async (
            Guid userId,
            [AsParameters] PaginationQuery pagination,
            GetOrdersByUserHandler handler,
            CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(userId, pagination, ct);
            if (result.IsFailed)
                return result.ToProblemDetails();

            return Results.Ok(result.Value);
        })
        .CacheOutput(CachePolicies.Orders)
        .RequireRateLimiting(RateLimitingPolicies.ApiStandard)
        .WithTags("Orders");
    }
}

