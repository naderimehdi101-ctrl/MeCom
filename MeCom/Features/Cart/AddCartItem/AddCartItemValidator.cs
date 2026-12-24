namespace MeCom.Features.Cart.AddCartItem;

public sealed class AddCartItemValidator : AbstractValidator<AddCartItemRequest>
{
    public AddCartItemValidator()
    {
        RuleFor(x => x.ProductId).ValidProductId();
        RuleFor(x => x.Quantity).ValidCartQuantity();
    }
}
