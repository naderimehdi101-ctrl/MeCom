namespace MeCom.Extensions;

public static class MeComServices
{
    public static WebApplicationBuilder AddMeComServices(this WebApplicationBuilder builder)
    {
        var handlers =
            typeof(Program)
            .Assembly
            .GetTypes()
            .Where(x => x.IsClass && !x.IsAbstract && x.Name.EndsWith("Handler"));

        foreach (var handler in handlers)
            builder.Services.AddScoped(handler);

        return builder;
    }
}
