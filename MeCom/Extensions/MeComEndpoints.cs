using System.Reflection;

namespace MeCom.Extensions;

public interface IEndpoint
{
    static abstract void MapEndpoint(IEndpointRouteBuilder app);
}

public static class MeComEndpoints
{
    public static IEndpointRouteBuilder MapEndpoints(
        this IEndpointRouteBuilder app,
        Assembly? assembly = null)
    {
        var targetAssembly = assembly ?? Assembly.GetExecutingAssembly();

        var endpointTypes = targetAssembly
            .GetTypes()
            .Where(t =>
                t is { IsAbstract: false, IsInterface: false } &&
                t.IsAssignableTo(typeof(IEndpoint)));

        foreach (var type in endpointTypes)
        {
            var method = type.GetMethod(
                nameof(IEndpoint.MapEndpoint),
                BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static,
                binder: null,
                types: [typeof(IEndpointRouteBuilder)],
                modifiers: null);

            method?.Invoke(null, [app]);
        }

        return app;
    }
}
