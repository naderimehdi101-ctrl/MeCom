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
    JwtTokenService jwtTokenService,
    TimeProvider timeProvider)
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

        var token = jwtTokenService.GenerateJwtToken(user);

        var rawRefreshToken = RefreshTokenHelper.GenerateToken();
        
        var refreshToken = new RefreshToken
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            TokenHash = RefreshTokenHelper.HashToken(rawRefreshToken),
            CreatedAtUtc = timeProvider.GetUtcNow().UtcDateTime,
            ExpiresAtUtc = timeProvider.GetUtcNow().UtcDateTime.AddDays(jwtOptions.Value.RefreshTokenExpiryDays)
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
}

public sealed class LoginValidator : AbstractValidator<LoginRequest>
{
    public LoginValidator()
    {
        RuleFor(x => x.Email)
            .ValidEmail();

        RuleFor(x => x.Password)
            .ValidPassword();
    }
}