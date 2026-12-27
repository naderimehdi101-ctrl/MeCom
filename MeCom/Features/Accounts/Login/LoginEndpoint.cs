namespace MeCom.Features.Accounts.Login;

public sealed class LoginEndpoint : IEndpoint
{
    public static void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/accounts/login", async (
            LoginRequest request,
            LoginHandler handler) =>
        {
            var result = await handler.HandleAsync(request);
            if (result.IsFailed)
                return result.ToProblemDetails();

            return Results.Ok(result.Value);
        })
        .AddEndpointFilter<ValidationFilter<LoginRequest>>()
        .RequireRateLimiting(RateLimitingPolicies.AuthStrict)
        .WithTags("Accounts");
    }
}
