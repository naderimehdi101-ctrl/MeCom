namespace MeCom.Features.Products.CreateProduct;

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