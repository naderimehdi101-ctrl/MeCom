namespace MeCom.Features.Products.GetAllProducts;

public sealed record ProductListItemResponse(
    int CursorId,
    Guid Id,
    string Name,
    string Sku,
    long PriceCents,
    string Currency,
    int StockQuantity,
    DateTimeOffset CreatedAt
);

public sealed class GetAllProductsHandler(MeComDbContext db)
{
    public async Task<Result<CursorPagedResponse<ProductListItemResponse>>> HandleAsync(
        PaginationQuery query,
        CancellationToken ct = default)
    {
        var products = await db.Products
            .AsNoTracking()
            .OrderBy(p => p.CreatedAt)
            .ThenBy(p => p.Id)
            .ToListAsync(ct);

        var projected = products
            .Select((p, index) => new ProductListItemResponse(
                CursorId: index + 1,
                Id: p.Id,
                Name: p.Name,
                Sku: p.Sku,
                PriceCents: p.PriceCents,
                Currency: p.Currency,
                StockQuantity: p.StockQuantity,
                CreatedAt: p.CreatedAt))
            .AsQueryable();

        var page = await projected.ToCursorPageAsync(
            lastId: query.LastId,
            pageSize: query.PageSize,
            IdSelector: x => x.CursorId,
            ct: ct);

        return Result.Ok(page);
    }
}