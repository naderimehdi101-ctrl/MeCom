
namespace MeCom.Helpers;


public sealed class JwtTokenService(
    IOptions<JwtOptions> jwtOptions,
    JwtSigningKeyProvider signingKeyProvider)
{
    public string GenerateJwtToken(User user)
    {
        var jwtKey = jwtOptions.Value.Key 
            ?? throw new InvalidOperationException("Jwt:key is missing");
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