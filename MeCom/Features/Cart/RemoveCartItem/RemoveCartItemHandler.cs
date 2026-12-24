namespace MeCom.Features.Cart.RemoveCartItem;

public sealed class RemoveCartItemHandler(MeComDbContext db)
{
    public async Task<Result> HandleAsync(
        Guid cartId,
        Guid itemId,
        CancellationToken ct = default)
    {
        var item = await db.CartItems
            .FirstOrDefaultAsync(i => i.CartId == cartId && i.Id == itemId, ct);

        if (item is null)
            return Result.Fail(new NotFoundError("Cart Item", cartId));

        db.CartItems.Remove(item);
        await db.SaveChangesAsync(ct);

        return Result.Ok();
    }
}
