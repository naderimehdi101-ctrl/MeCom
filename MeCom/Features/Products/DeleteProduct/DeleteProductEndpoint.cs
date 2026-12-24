namespace MeCom.Features.Products.DeleteProduct;

public sealed class DeleteProductEndpoint : IEndpoint
{
    public static void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapDelete("/products/{id:guid}", async (
            Guid id,
            DeleteProductHandler handler,
            CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(id, ct);
            if (result.IsFailed)
                return result.ToProblemDetails();

            return Results.NoContent();
        })
        .WithTags("Products");
    }
}