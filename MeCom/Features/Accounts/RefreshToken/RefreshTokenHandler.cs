namespace MeCom.Features.Accounts.Refresh;

public sealed record RefreshTokenRequest(string RefreshToken);

public sealed record RefreshTokenResponse(
    Guid Id,
    string Token,
    string RefreshToken,
    string Email,
    Role Role);

public sealed class RefreshHandler(
    MeComDbContext db,
    IOptions<JwtOptions> jwtOptions,
    JwtTokenService jwtTokenService)
{
    public async Task<Result<RefreshTokenResponse>> HandleAsync(
        RefreshTokenRequest request,
        TimeProvider timeProvider,
        CancellationToken ct = default)
    {
        var tokenHash = RefreshTokenHelper.HashToken(request.RefreshToken);

        var existing = await db.RefreshTokens
            .Include(x => x.User)
            .FirstOrDefaultAsync(x => x.TokenHash == tokenHash, ct);

        if (existing is null || existing.IsExpired)
            return Result.Fail<RefreshTokenResponse>("Invalid or expired refreshToken.");

        if (existing.IsRevoked)
        {
            var activeTokens = await db.RefreshTokens
                .Where(x => x.UserId == existing.UserId && x.RevokedAtUtc == null)
                .ToListAsync(ct);

            foreach (var t in activeTokens)
                t.RevokedAtUtc = timeProvider.GetUtcNow().UtcDateTime;

            await db.SaveChangesAsync(ct);

            return Result.Fail<RefreshTokenResponse>("Refresh token reuse detected.");
        }

        var rawNewRefreshToken = RefreshTokenHelper.GenerateToken();
        var newRefreshToken = new RefreshToken
        {
            Id = Guid.NewGuid(),
            UserId = existing.UserId,
            TokenHash = RefreshTokenHelper.HashToken(rawNewRefreshToken),
            CreatedAtUtc = timeProvider.GetUtcNow().UtcDateTime,
            ExpiresAtUtc = timeProvider.GetUtcNow().UtcDateTime.AddDays(jwtOptions.Value.RefreshTokenExpiryDays)
        };

        existing.RevokedAtUtc = timeProvider.GetUtcNow().UtcDateTime;
        existing.ReplacedByTokenId = newRefreshToken.Id;

        db.RefreshTokens.Add(newRefreshToken);
        await db.SaveChangesAsync();

        var jwt = jwtTokenService.GenerateJwtToken(existing.User);

        return Result.Ok(new RefreshTokenResponse(
            existing.User.Id,
            jwt,
            rawNewRefreshToken,
            existing.User.Email,
            existing.User.Role));
    }
}