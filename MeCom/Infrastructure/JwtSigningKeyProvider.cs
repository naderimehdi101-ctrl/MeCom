namespace MeCom.Infrastructures;

public sealed class JwtSigningKeyProvider
{
    public SymmetricSecurityKey SigningKey { get; }
    public SigningCredentials SigningCredentials { get; }

    public JwtSigningKeyProvider(IOptions<JwtOptions> options)
    {
        var jwt = options.Value;
        if(string.IsNullOrEmpty(jwt.Key))
            throw new InvalidOperationException("Jwt:Key is missing");

        SigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Key));
        SigningCredentials = new SigningCredentials(SigningKey, SecurityAlgorithms.HmacSha256);  
    }
}