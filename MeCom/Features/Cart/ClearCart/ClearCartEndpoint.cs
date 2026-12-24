namespace MeCom.Features.Cart.ClearCart;

public sealed class ClearCartEndpoint : IEndpoint
{
    public static void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapDelete("/carts/{cartId:guid}/items", async (
            Guid cartId,
            ClearCartHandler handler,
            CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(cartId, ct);
            if (result.IsFailed)
                return result.ToProblemDetails();

            return Results.NoContent();
        })
        .WithTags("Cart");
    }
}
