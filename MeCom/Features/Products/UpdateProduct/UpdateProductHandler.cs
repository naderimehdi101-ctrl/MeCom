namespace MeCom.Features.Products.UpdateProduct;

public sealed record UpdateProductRequest(
    string Name,
    string Sku,
    long PriceCents,
    string Currency,
    int StockQuantity);

public sealed record UpdateProductResponse(
    Guid Id,
    string Name,
    string Sku,
    long PriceCents,
    string Currency,
    int StockQuantity,
    DateTimeOffset CreatedAt);

public sealed class UpdateProductHandler(MeComDbContext db)
{
    public async Task<Result<UpdateProductResponse>> HandleAsync(
        Guid id,
        UpdateProductRequest request,
        CancellationToken ct = default)
    {
        var product = await db.Products
            .FirstOrDefaultAsync(x => x.Id == id, ct);

        if (product is null)
            return Result.Fail<UpdateProductResponse>(new NotFoundError("Product", id));

        var sku = request.Sku.Trim().ToUpperInvariant();

        var skuInUse = await db.Products
            .AnyAsync(x => x.Sku == sku && x.Id != id, ct);

        if (skuInUse)
            return Result.Fail<UpdateProductResponse>(
                new ConflictError($"A product with SKU '{sku}' already exists."));

        product.Name = request.Name.Trim();
        product.Sku = sku;
        product.PriceCents = request.PriceCents;
        product.Currency = request.Currency.Trim().ToUpperInvariant();
        product.StockQuantity = request.StockQuantity;

        await db.SaveChangesAsync(ct);

        return Result.Ok(new UpdateProductResponse(
            product.Id,
            product.Name,
            product.Sku,
            product.PriceCents,
            product.Currency,
            product.StockQuantity,
            product.CreatedAt));
    }
}

public sealed class UpdateProductValidator : AbstractValidator<UpdateProductRequest>
{
    public UpdateProductValidator()
    {
        RuleFor(x => x.Name).ValidName();
        RuleFor(x => x.Sku).ValidSku();
        RuleFor(x => x.PriceCents).ValidPriceCents();
        RuleFor(x => x.Currency).ValidCurrency();
        RuleFor(x => x.StockQuantity).ValidStockQuantity();
    }
}