
using MeCom.BackgroundServices;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
//Program.cs

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddOptions<JwtOptions>()
    .BindConfiguration(JwtOptions.SectionName)
    .ValidateDataAnnotations()
    .ValidateOnStart();

builder.Services.AddSingleton<JwtSigningKeyProvider>();
builder.Services.AddSingleton(TimeProvider.System);  
builder.Services.AddSingleton<IOutboxDispatcher, LoggingOutboxDispatcher>();

builder.Services.AddDbContext<MeComDbContext>(options => options.UseSqlite("Data Source=MeCom.db"));
builder.Services.AddMeComHealthChecks();

builder.Services.AddSingleton<IPasswordHasher<User>, PasswordHasher<User>>();
builder.Services.AddValidatorsFromAssembly(typeof(Program).Assembly);

builder.Services.AddRateLimiting(builder.Configuration);

builder.Services.AddMeComOutputCache();

builder.AddMeComServices();

builder.AddAuthentication();
builder.AddAuthorization();

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

builder.AddSwaggerAuth();

var app = builder.Build();

await app.SeedDatabaseAsync();

app.UseExceptionHandler();

app.UseOutputCache();

app.UseSwaggerAndSwaggerUI();

app.UseAuthentication();
app.UseRateLimiter();
app.UseAuthorization();

app.MapEndpoints(typeof(Program).Assembly);

app.MapHealthCheckEndpoints();

app.UseHttpsRedirection();

app.Run();