
namespace MeCom.Infrastructures;


public static class Authentication
{
    public static WebApplicationBuilder AddAuthentication(this WebApplicationBuilder builder)
    {
        builder.Services.AddAuthentication(
            JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer();
            
        builder.Services
            .AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
            .Configure<IOptions<JwtOptions>, JwtSigningKeyProvider>(
                (bearerOptions, jwtOptions, keyProvider) =>
                {
                    bearerOptions.TokenValidationParameters = new()
                    {
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,
                        ClockSkew = TimeSpan.Zero,
                        
                        ValidIssuer = jwtOptions.Value.Issuer,
                        ValidAudience = jwtOptions.Value.Audience,
                        
                        IssuerSigningKey = keyProvider.SigningKey
                    };
                });
                
        return builder;        
    }
}

public static class Authorization
{
    public static WebApplicationBuilder AddAuthorization(this WebApplicationBuilder builder)
    {
        builder.Services.AddAuthorization(options =>
        {
        options.AddPolicy("Admin", policy => policy.RequireRole(Role.Admin.ToString()));
        options.AddPolicy("User", policy => policy.RequireRole(Role.User.ToString()));
        });

        return builder;
    }
}