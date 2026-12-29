namespace MeCom.Features.Products.CreateProduct;

public sealed record CreateProductRequest(
    string Name,
    string Sku,
    long PriceCents,
    string Currency = "EUR",
    int StockQuantity = 0);

public sealed record CreateProductResponse(
    Guid Id,
    string Name,
    string Sku,
    long PriceCents,
    string Currency,
    int StockQuantity,
    DateTimeOffset CreatedAt);

public sealed class CreateProductHandler(MeComDbContext db)
{
    public async Task<Result<CreateProductResponse>> HandleAsync(
        CreateProductRequest request,
        CancellationToken ct = default)
    {
        var sku = request.Sku.Trim().ToUpperInvariant();

        var skuExists = await db.Products.AnyAsync(x => x.Sku == sku, ct);
        if (skuExists)
            return Result.Fail<CreateProductResponse>(
                new ConflictError($"A product with SKU '{sku}' already exists."));

        var product = new Product
        {
            Id = Guid.NewGuid(),
            Name = request.Name.Trim(),
            Sku = sku,
            PriceCents = request.PriceCents,
            Currency = request.Currency.Trim().ToUpperInvariant(),
            StockQuantity = request.StockQuantity,
            CreatedAt = DateTimeOffset.UtcNow
        };

        db.Products.Add(product);
        await db.SaveChangesAsync(ct);

        return Result.Ok(new CreateProductResponse(
            product.Id,
            product.Name,
            product.Sku,
            product.PriceCents,
            product.Currency,
            product.StockQuantity,
            product.CreatedAt));
    }
}

public sealed class CreateProductValidator : AbstractValidator<CreateProductRequest>
{
    public CreateProductValidator()
    {
        RuleFor(x => x.Name).ValidName();
        RuleFor(x => x.Sku).ValidSku();
        RuleFor(x => x.PriceCents).ValidPriceCents();
        RuleFor(x => x.Currency).ValidCurrency();
        RuleFor(x => x.StockQuantity).ValidStockQuantity();
    }
}