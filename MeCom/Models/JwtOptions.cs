namespace MeCom.Models;

public sealed class JwtOptions
{
    public const string SectionName = "Jwt";
    [Required, MinLength(32)] public required string Key { get; init; }
    [Required] public required string Issuer { get; init; }
    [Required] public required string Audience { get; init; }
    [Range(1, 1440)] public int ExpiryMinutes { get; init; } = 60;
    [Range(1, 90)]public int RefreshTokenExpiryDays { get; init; } = 7;
}