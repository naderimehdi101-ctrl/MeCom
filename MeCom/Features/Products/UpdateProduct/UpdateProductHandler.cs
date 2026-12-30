using System.Runtime.CompilerServices;

namespace MeCom.Features.Products.UpdateProduct;

public sealed record UpdateProductRequest(
    string Name,
    string Sku,
    long PriceCents,
    string Currency,
    int StockQuantity,
    long Version);

public sealed record UpdateProductResponse(
    Guid Id,
    string Name,
    string Sku,
    long PriceCents,
    string Currency,
    int StockQuantity,
    DateTimeOffset CreatedAt,
    long Version);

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

        if(product.Version != request.Version)
            return Result.Fail<UpdateProductResponse>(
                new ConflictError("Product was updated by someone else. Refresh and try again."));        

        product.Name = request.Name.Trim();
        product.Sku = sku;
        product.PriceCents = request.PriceCents;
        product.Currency = request.Currency.Trim().ToUpperInvariant();
        product.StockQuantity = request.StockQuantity;
        product.Version++;

        await db.SaveChangesAsync(ct);

        return Result.Ok(new UpdateProductResponse(
            product.Id,
            product.Name,
            product.Sku,
            product.PriceCents,
            product.Currency,
            product.StockQuantity,
            product.CreatedAt,
            product.Version));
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