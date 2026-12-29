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
    JwtSigningKeyProvider signingKeyProvider)
{
    public async Task<Result<RefreshTokenResponse>> HandleAsync(
        RefreshTokenRequest request,
        CancellationToken ct = default)
    {
        var now = DateTime.UtcNow;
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
                t.RevokedAtUtc = now;

            await db.SaveChangesAsync(ct);

            return Result.Fail<RefreshTokenResponse>("Refresh token reuse detected.");
        }

        var rawNewRefreshToken = RefreshTokenHelper.GenerateToken();
        var newRefreshToken = new RefreshToken
        {
            Id = Guid.NewGuid(),
            UserId = existing.UserId,
            TokenHash = RefreshTokenHelper.HashToken(rawNewRefreshToken),
            CreatedAtUtc = now,
            ExpiresAtUtc = now.AddDays(jwtOptions.Value.RefreshTokenExpiryDays)
        };

        existing.RevokedAtUtc = now;
        existing.ReplacedByTokenId = newRefreshToken.Id;

        db.RefreshTokens.Add(newRefreshToken);
        await db.SaveChangesAsync();

        var jwt = GenerateJwtToken(existing.User);

        return Result.Ok(new RefreshTokenResponse(
            existing.User.Id,
            jwt,
            rawNewRefreshToken,
            existing.User.Email,
            existing.User.Role));
    }

    private string GenerateJwtToken(User user)
    {
        var jwtKey = jwtOptions.Value.Key ?? throw new InvalidOperationException("Jwt:key is missing");
        var jwtIssuer = jwtOptions.Value.Issuer;
        var jwtAudience = jwtOptions.Value.Audience;

        var key = signingKeyProvider.SigningKey;
        var credentials = signingKeyProvider.SigningCredentials;

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, user.Email),
            new Claim(ClaimTypes.Role, user.Role.ToString())
        };

        var token = new JwtSecurityToken(
            issuer: jwtIssuer,
            audience: jwtAudience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(jwtOptions.Value.ExpiryMinutes),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}