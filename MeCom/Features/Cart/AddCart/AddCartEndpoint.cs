namespace MeCom.Features.Cart.AddCart;

public sealed class AddCartEndpoint : IEndpoint
{
    public static void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/carts", async (
            AddCartRequest request,
            AddCartHandler handler,
            CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(request, ct);
            if (result.IsFailed)
                return result.ToProblemDetails();

            return Results.Created($"/carts/{result.Value.Id}", result.Value);
        })
        .AddEndpointFilter<ValidationFilter<AddCartRequest>>()
        .WithTags("Cart");
    }
}
