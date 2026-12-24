namespace MeCom.Features.Products.UpdateProduct;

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