

var builder = WebApplication.CreateBuilder();


builder.Services
    .AddOptions<JwtOptions>()
    .BindConfiguration(JwtOptions.SectionName)
    .ValidateDataAnnotations()
    .ValidateOnStart();
    
builder.Services.AddSingleton<JwtSigningKeyProvider>();

builder.Services.AddDbContext<MeComDbContext>(options => 
    options.UseNpgsql("Data Source=MeCom.db"));   

builder.AddMeComServices();

builder.AddAuthentication();
builder.AddAuthorization();

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

var app = builder.Build();

app.MapEndpoints();


app.Run();