public sealed class CreateProductEndpoint : IEndpoint
{
    public static void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/products", async (
            CreateProductRequest request,
            CreateProductHandler handler,
            IOutputCacheStore cache,
            CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(request, ct);
            if (result.IsFailed)
                return result.ToProblemDetails();
                
            await cache.EvictByTagAsync(CacheTags.Products, ct);    

            return Results.Created($"/products/{result.Value.Id}", result.Value);
        })
        .RequireAuthorization(Role.Admin.ToString())
        .AddEndpointFilter<ValidationFilter<CreateProductRequest>>()
        .AddEndpointFilter<IdempotencyFilter>()
        .WithTags("Products");
    }
}