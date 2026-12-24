namespace MeCom.Features.Cart.RemoveCartItem;

public sealed class RemoveCartItemEndpoint : IEndpoint
{
    public static void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapDelete("/carts/{cartId:guid}/items/{itemId:guid}", async (
            Guid cartId,
            Guid itemId,
            RemoveCartItemHandler handler,
            CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(cartId, itemId, ct);
            if (result.IsFailed)
                return result.ToProblemDetails();

            return Results.NoContent();
        })
        .WithTags("Cart");
    }
}
