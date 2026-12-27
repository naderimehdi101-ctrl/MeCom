
using System.Security.Cryptography;
using System.Text.Json;

namespace MeCom.Globals;

public sealed class IdempotencyFilter(MeComDbContext db) : IEndpointFilter
{
    private const string HeaderName = "idempotency-key";
    private static readonly TimeSpan KeyTtl = TimeSpan.FromHours(24);

    public async ValueTask<object?> InvokeAsync(
        EndpointFilterInvocationContext context,
        EndpointFilterDelegate next
    )
    {
        var httpContext = context.HttpContext;
        if (!httpContext.Request.Headers.TryGetValue(HeaderName, out var keyValues) ||
        string.IsNullOrWhiteSpace(keyValues.ToString()))
        {
            return Results.BadRequest(new { error = $"Missing required {HeaderName}' header!" });
        }

        var key = keyValues.ToString().Trim();

        int? userId = httpContext.User.GetUserId();
        var method = httpContext.Request.Method;
        var path = httpContext.Request.Path.Value ?? string.Empty;
        var requestHash = ComputeRequestHash(method, path, context.Arguments);

        var ct = httpContext.RequestAborted;
        var now = DateTime.UtcNow;

        var existing = await db.IdempotencyRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Key == key && x.UserId == userId && x.ExpiresAt > now, ct);

        if (existing is not null && existing.RequestHash != requestHash)
            return Results.Conflict(new { error = "This Idempotency-Key was already used with a different request payload." });

        if (existing is not null)
            return Results.Content(existing.ResponseBody, "application/json", statusCode: existing.StatusCode);

        var result = await next(context);

        if (result is IStatusCodeHttpResult { StatusCode: >= 200 and < 300 } statusResult)
        {
            var body = result is IValueHttpResult { Value: not null } valueResult
                ? JsonSerializer.Serialize(valueResult.Value)
                : string.Empty;

            db.IdempotencyRecords.Add(new IdempotencyRecord
            {
                Key = key,
                UserId = userId,
                HttpMethod = method,
                RequestPath = path,
                RequestHash = requestHash,
                StatusCode = statusResult.StatusCode.Value,
                ResponseBody = body,
                CreatedAt = now,
                ExpiresAt = now.Add(KeyTtl)
            });

            try
            {
                await db.SaveChangesAsync(ct);
            }
            catch (DbUpdateException)
            {

            }
        }

        return result;
    }

    private static string ComputeRequestHash(string method, string path, IList<object?> arguments)
    {
        var payload = arguments.FirstOrDefault(arg =>
            arg is not null &&
            arg is not CancellationToken &&
            arg is not ClaimsPrincipal &&
            arg is not HttpContext &&
            arg is not IOutputCacheStore &&
            !arg.GetType().Name.EndsWith("Handler"));

        var raw = $"{method}:{path}:{JsonSerializer.Serialize(payload)}";
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(raw));
        return Convert.ToHexString(bytes);
    }
}