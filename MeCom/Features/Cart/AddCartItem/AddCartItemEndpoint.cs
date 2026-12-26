namespace MeCom.Features.Cart.AddCartItem;

public sealed class AddCartItemEndpoint : IEndpoint
{
    public static void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/carts/{cartId:guid}/items", async (
            Guid cartId,
            AddCartItemRequest request,
            AddCartItemHandler handler,
            CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(cartId, request, ct);
            if (result.IsFailed)
                return result.ToProblemDetails();

            return Results.Created($"/carts/{cartId}/items/{result.Value.Id}", result.Value);
        })
        .AddEndpointFilter<ValidationFilter<AddCartItemRequest>>()
        .WithTags("Cart");
    }
}
