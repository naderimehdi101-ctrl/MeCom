namespace MeCom.Features.Cart.GetCartByUser;

public sealed record GetCartByUserItemResponse(
    Guid Id,
    Guid ProductId,
    string ProductName,
    long UnitPriceCents,
    string Currency,
    int Quantity,
    long LineTotalCents
);

public sealed record GetCartByUserResponse(
    Guid Id,
    Guid UserId,
    DateTimeOffset CreatedAt,
    IReadOnlyList<GetCartByUserItemResponse> Items,
    int TotalItems,
    long SubtotalCents
);

public sealed class GetCartByUserHandler(MeComDbContext db)
{
    public async Task<Result<GetCartByUserResponse>> HandleAsync(
        Guid userId,
        CancellationToken ct = default)
    {
        var cart = await db.Carts
            .AsNoTracking()
            .Include(c => c.Items)
                .ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(c => c.UserId == userId, ct);

        if (cart is null)
            return Result.Fail<GetCartByUserResponse>(new NotFoundError("Cart", userId));

        var items = cart.Items
            .Select(i => new GetCartByUserItemResponse(
                i.Id,
                i.ProductId,
                i.Product.Name,
                i.Product.PriceCents,
                i.Product.Currency,
                i.Quantity,
                LineTotalCents: i.Product.PriceCents * i.Quantity))
            .ToList();

        return Result.Ok(new GetCartByUserResponse(
            cart.Id,
            cart.UserId,
            cart.CreatedAt,
            items,
            TotalItems: items.Sum(i => i.Quantity),
            SubtotalCents: items.Sum(i => i.LineTotalCents)));
    }
}
