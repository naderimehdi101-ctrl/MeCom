public sealed class CreateProductEndpoint : IEndpoint
{
    public static void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/products", async (
            CreateProductRequest request,
            CreateProductHandler handler,
            CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(request, ct);
            if (result.IsFailed)
                return result.ToProblemDetails();

            return Results.Created($"/products/{result.Value.Id}", result.Value);
        })
        .AddEndpointFilter<ValidationFilter<CreateProductRequest>>()
        .WithTags("Products");
    }
}