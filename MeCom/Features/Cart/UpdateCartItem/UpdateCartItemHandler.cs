namespace MeCom.Features.Cart.UpdateCartItem;

public sealed record UpdateCartItemRequest(int Quantity);

public sealed record UpdateCartItemResponse(
    Guid Id,
    Guid CartId,
    Guid ProductId,
    int Quantity
);

public sealed class UpdateCartItemHandler(MeComDbContext db)
{
    public async Task<Result<UpdateCartItemResponse>> HandleAsync(
        Guid cartId,
        Guid itemId,
        UpdateCartItemRequest request,
        CancellationToken ct = default)
    {
        var item = await db.CartItems
            .Include(i => i.Product)
            .FirstOrDefaultAsync(i => i.CartId == cartId && i.Id == itemId, ct);

        if (item is null)
            return Result.Fail<UpdateCartItemResponse>(new NotFoundError("CartItem", itemId));

        if (request.Quantity > item.Product.StockQuantity)
            return Result.Fail<UpdateCartItemResponse>(
                new ConflictError($"Insufficient stock for product '{item.ProductId}'."));

        item.Quantity = request.Quantity;
        await db.SaveChangesAsync(ct);

        return Result.Ok(new UpdateCartItemResponse(
            item.Id,
            item.CartId,
            item.ProductId,
            item.Quantity));
    }
}

public sealed class UpdateCartItemValidator : AbstractValidator<UpdateCartItemRequest>
{
    public UpdateCartItemValidator()
    {
        RuleFor(x => x.Quantity).ValidCartQuantity();
    }
}