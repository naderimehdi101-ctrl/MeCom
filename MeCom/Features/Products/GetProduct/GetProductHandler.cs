namespace MeCom.Features.Products.GetProduct;

public sealed record GetProductResponse(
    Guid Id,
    string Name,
    string Sku,
    long PriceCents,
    string Currency,
    int StockQuantity,
    DateTimeOffset CreatedAt);

public sealed class GetProductHandler(MeComDbContext db)
{
    public async Task<Result<GetProductResponse>> HandleAsync(
        Guid id,
        CancellationToken ct = default)
    {
        var product = await db.Products
            .AsNoTracking()
            .Where(x => x.Id == id)
            .Select(x => new GetProductResponse(
                x.Id,
                x.Name,
                x.Sku,
                x.PriceCents,
                x.Currency,
                x.StockQuantity,
                x.CreatedAt))
            .FirstOrDefaultAsync(ct);

        if (product is null)
            return Result.Fail<GetProductResponse>(new NotFoundError("Product", id));

        return Result.Ok(product);
    }
}