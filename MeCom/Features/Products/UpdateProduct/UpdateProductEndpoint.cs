namespace MeCom.Features.Products.UpdateProduct;

public sealed class UpdateProductEndpoint : IEndpoint
{
    public static void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPut("/products/{id:guid}", async (
            Guid id,
            UpdateProductRequest request,
            UpdateProductHandler handler,
            IOutputCacheStore cache,
            CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(id, request, ct);
            if (result.IsFailed)
                return result.ToProblemDetails();
                
            await cache.EvictByTagAsync(CacheTags.Products, ct);    

            return Results.Ok(result.Value);
        })
        .RequireAuthorization(Role.Admin.ToString())
        .AddEndpointFilter<ValidationFilter<UpdateProductRequest>>()
        .WithTags("Products");
    }
}