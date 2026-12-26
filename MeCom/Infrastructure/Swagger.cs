namespace MeCom.Infrastructures;

public static class Swagger
{
    public static WebApplicationBuilder AddSwaggerAuth(this WebApplicationBuilder builder)
    {
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen(options =>
        {
            options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                Name = "Authorization",
                Type = SecuritySchemeType.Http,
                Scheme = "Bearer",
                BearerFormat = "JWT",
                In = ParameterLocation.Header,
                Description = "Enter JWT token directly"
            });

            options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
            {
                [new OpenApiSecuritySchemeReference("Bearer", document)] = []
            });
        });
        return builder;
    }

    public static WebApplication UseSwaggerAndSwaggerUI(this WebApplication app)
    {
        app.UseSwagger();
        app.UseSwaggerUI(options =>
            {
                // Automatically attach a random idempotency-key to mutating requests
                options.UseRequestInterceptor(@"(request) => {
                const method = (request.method || '').toUpperCase();
                    const isMutating = method === 'POST' || method === 'PUT' || method === 'PATCH';

                    if (isMutating) {
                        request.headers = request.headers || {};
                    if (!request.headers['idempotency-key']) {
                        request.headers['idempotency-key'] =
                (window.crypto && crypto.randomUUID)
                    ? crypto.randomUUID()
                    : Date.now().toString() + '-' + Math.random().toString(36).slice(2);
                    }
                }
                    return request;
}");


                options.UseResponseInterceptor(@"(httpResponse) => {
                const isSuccessfulLogin =
                    httpResponse.url.endsWith('/accounts/login') &&
                    httpResponse.status === 200;

                if (isSuccessfulLogin) {
                    const loginResponseBody = JSON.parse(httpResponse.text);

                    if (loginResponseBody.token) {
                        window.ui.preauthorizeApiKey('Bearer', loginResponseBody.token);
                    }
                }
                return httpResponse;
            }");
            });

        return app;
    }
}