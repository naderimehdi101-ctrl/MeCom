
using System.Security.Cryptography;

namespace MeCom.Helpers;

public static class RefreshTokenHelper
{
    public static string GenerateToken()
    {
        var bytes = RandomNumberGenerator.GetBytes(64);
            return Convert.ToBase64String(bytes);
    }
    
    public static string HashToken(string rawToken)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(rawToken));
            return Convert.ToHexString(bytes);
    }
}