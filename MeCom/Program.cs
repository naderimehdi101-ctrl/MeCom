var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddOptions<JwtOptions>()
    .BindConfiguration(JwtOptions.SectionName)
    .ValidateDataAnnotations()
    .ValidateOnStart();

builder.Services
    .AddOptions<OutboxOptions>()
    .BindConfiguration(OutboxOptions.SectionName)
    .ValidateDataAnnotations()
    .ValidateOnStart();

builder.Services.AddDbContext<MeComDbContext>(options => options.UseSqlite("Data Source=MeCom.db"));
builder.Services.AddMeComHealthChecks();

builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddSingleton<JwtSigningKeyProvider>();
builder.Services.AddSingleton<IPasswordHasher<User>, PasswordHasher<User>>();
builder.Services.AddSingleton<IOutboxDispatcher, LoggingOutboxDispatcher>();

builder.Services.AddValidatorsFromAssembly(typeof(Program).Assembly);

builder.AddMeComServices();

builder.Services.AddHostedService<IdempotencyCleanupService>();
builder.Services.AddHostedService<OutboxProcessorWorker>();
builder.Services.AddHostedService<ExpiredOrderWorker>();

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

builder.AddAuthentication();
builder.AddAuthorization();
builder.Services.AddRateLimiting(builder.Configuration);
builder.Services.AddMeComOutputCache();

builder.AddSwaggerAuth();

var app = builder.Build();

await app.SeedDatabaseAsync();

app.UseExceptionHandler();
app.UseHttpsRedirection();

app.UseSwaggerAndSwaggerUI();

app.UseOutputCache();
app.UseAuthentication();
app.UseRateLimiter();
app.UseAuthorization();

app.MapHealthCheckEndpoints();
app.MapEndpoints(typeof(Program).Assembly);

app.Run();
