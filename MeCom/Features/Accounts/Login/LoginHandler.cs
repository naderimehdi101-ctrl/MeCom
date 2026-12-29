namespace MeCom.Features.Accounts.Login;

public sealed record LoginRequest(
    string Email,
    string Password);

public sealed record LoginResponse(
    Guid Id,
    string Token,
    string RefreshToken,
    string Email,
    Role Role);

public sealed class LoginHandler(
    MeComDbContext db,
    IPasswordHasher<User> hasher,
    IOptions<JwtOptions> jwtOptions,
    JwtSigningKeyProvider signingKeyProvider)
{
    public async Task<Result<LoginResponse>> HandleAsync(
        LoginRequest request,
        CancellationToken ct = default)
    {
        var email = request.Email.ToLower().Trim();

        var user = await db.Users.FirstOrDefaultAsync(x => x.Email == email, ct);
        if (user is null)
            return Result.Fail<LoginResponse>("Invalid email or password");

        var verifyPassword = hasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);
        if (verifyPassword == PasswordVerificationResult.Failed)
            return Result.Fail<LoginResponse>("Invalid email or password");

        var token = GenerateJwtToken(user);

        var rawRefreshToken = RefreshTokenHelper.GenerateToken();
        var now = DateTime.UtcNow;

        var refreshToken = new RefreshToken
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            TokenHash = RefreshTokenHelper.HashToken(rawRefreshToken),
            CreatedAtUtc = now,
            ExpiresAtUtc = now.AddDays(jwtOptions.Value.RefreshTokenExpiryDays)
        };

        db.RefreshTokens.Add(refreshToken);
        await db.SaveChangesAsync(ct);

        return Result.Ok(new LoginResponse(
            user.Id,
            token,
            rawRefreshToken,
            user.Email,
            user.Role));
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