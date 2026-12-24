namespace MeCom.Features.Cart.UpdateCartItem;

public sealed class UpdateCartItemValidator : AbstractValidator<UpdateCartItemRequest>
{
    public UpdateCartItemValidator()
    {
        RuleFor(x => x.Quantity).ValidCartQuantity();
    }
}

