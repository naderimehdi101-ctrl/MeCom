namespace MeCom.Features.Cart.AddCartItem;

public sealed record AddCartItemRequest(
    Guid ProductId,
    int Quantity
);

public sealed record AddCartItemResponse(
    Guid Id,
    Guid CartId,
    Guid ProductId,
    int Quantity
);

public sealed class AddCartItemHandler(MeComDbContext db)
{
    public async Task<Result<AddCartItemResponse>> HandleAsync(
        Guid cartId,
        AddCartItemRequest request,
        CancellationToken ct = default)
    {
        var cartExists = await db.Carts
            .AsNoTracking()
            .AnyAsync(c => c.Id == cartId, ct);

        if (!cartExists)
            return Result.Fail<AddCartItemResponse>(new NotFoundError("Cart", cartId));

        var product = await db.Products
            .FirstOrDefaultAsync(p => p.Id == request.ProductId, ct);

        if (product is null)
            return Result.Fail<AddCartItemResponse>(new NotFoundError("Product", request.ProductId));

        var existingItem = await db.CartItems
            .FirstOrDefaultAsync(i => i.CartId == cartId && i.ProductId == request.ProductId, ct);

        var targetQuantity = (existingItem?.Quantity ?? 0) + request.Quantity;
        if (targetQuantity > product.StockQuantity)
            return Result.Fail<AddCartItemResponse>(
                new ConflictError($"Insufficient stock for product '{request.ProductId}'."));

        if (existingItem is not null)
        {
            existingItem.Quantity = targetQuantity;
        }
        else
        {
            existingItem = new CartItem
            {
                Id = Guid.NewGuid(),
                CartId = cartId,
                ProductId = request.ProductId,
                Quantity = request.Quantity
            };
            db.CartItems.Add(existingItem);
        }

        await db.SaveChangesAsync(ct);

        return Result.Ok(new AddCartItemResponse(
            existingItem.Id,
            existingItem.CartId,
            existingItem.ProductId,
            existingItem.Quantity));
    }
}

public sealed class AddCartItemValidator : AbstractValidator<AddCartItemRequest>
{
    public AddCartItemValidator()
    {
        RuleFor(x => x.ProductId).ValidProductId();
        RuleFor(x => x.Quantity).ValidCartQuantity();
    }
}