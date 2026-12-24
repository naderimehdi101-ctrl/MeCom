namespace MeCom.Features.Cart.ClearCart;

public sealed class ClearCartHandler(MeComDbContext db)
{
    public async Task<Result> HandleAsync(
        Guid cartId,
        CancellationToken ct = default)
    {
        var cartExists = await db.Carts
            .AsNoTracking()
            .AnyAsync(c => c.Id == cartId, ct);

        if (!cartExists)
            return Result.Fail(new NotFoundError("Cart", cartId));

        await db.CartItems
            .Where(i => i.CartId == cartId)
            .ExecuteDeleteAsync(ct);

        return Result.Ok();
    }
}
