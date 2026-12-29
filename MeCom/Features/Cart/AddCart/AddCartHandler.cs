namespace MeCom.Features.Cart.AddCart;

public sealed record AddCartRequest(Guid UserId);

public sealed record CartResponse(
    Guid Id,
    Guid UserId,
    DateTimeOffset CreatedAt);

public sealed class AddCartHandler(MeComDbContext db)
{
    public async Task<Result<CartResponse>> HandleAsync(
        AddCartRequest request,
        CancellationToken ct = default)
    {
        var existingCart = await db.Carts
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.UserId == request.UserId, ct);

        if (existingCart is not null)
            return Result.Fail(new ConflictError($"Cart already exists for user {request.UserId}."));

        var cart = new Models.Cart
        {
            Id = Guid.NewGuid(),
            UserId = request.UserId,
            CreatedAt = DateTimeOffset.UtcNow
        };

        db.Carts.Add(cart);
        await db.SaveChangesAsync(ct);

        return Result.Ok(new CartResponse(
            cart.Id,
            cart.UserId,
            cart.CreatedAt));
    }
}

public sealed class AddCartValidator : AbstractValidator<AddCartRequest>
{
    public AddCartValidator()
    {
        RuleFor(x => x.UserId).ValidUserId();
    }
}