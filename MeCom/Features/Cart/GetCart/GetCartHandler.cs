namespace MeCom.Features.Cart.GetCart;

public sealed record GetCartItemResponse(
    Guid Id,
    Guid ProductId,
    string ProductName,
    long UnitPriceCents,
    string Currency,
    int Quantity,
    long LineTotalCents
);

public sealed record GetCartResponse(
    Guid Id,
    Guid UserId,
    DateTimeOffset CreatedAt,
    IReadOnlyList<GetCartItemResponse> Items,
    int TotalItems,
    long SubtotalCents
);

public sealed class GetCartHandler(MeComDbContext db)
{
    public async Task<Result<GetCartResponse>> HandleAsync(
        Guid cartId,
        CancellationToken ct = default)
    {
        var cart = await db.Carts
            .AsNoTracking()
            .Include(c => c.Items)
                .ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(c => c.Id == cartId, ct);

        if (cart is null)
            return Result.Fail(new NotFoundError("Cart", cartId));

        var items = cart.Items
            .Select(i => new GetCartItemResponse(
                i.Id,
                i.ProductId,
                i.Product.Name,
                i.Product.PriceCents,
                i.Product.Currency,
                i.Quantity,
                LineTotalCents: i.Product.PriceCents * i.Quantity))
            .ToList();

        return Result.Ok(new GetCartResponse(
            cart.Id,
            cart.UserId,
            cart.CreatedAt,
            items,
            TotalItems: items.Sum(i => i.Quantity),
            SubtotalCents: items.Sum(i => i.LineTotalCents)));
    }
}
