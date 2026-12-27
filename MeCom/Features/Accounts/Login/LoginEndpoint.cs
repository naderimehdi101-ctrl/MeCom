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
<<<<<<< HEAD
=======
        .RequireRateLimiting(RateLimitingPolicies.AuthStrict)
>>>>>>> fb77c58644d40f07b603f1f500c8456d27e38711
        .WithTags("Accounts");
    }
}
