namespace MeCom.Features.Cart.AddCart;

public sealed class AddCartValidator : AbstractValidator<AddCartRequest>
{
    public AddCartValidator()
    {
        RuleFor(x => x.UserId).ValidUserId();
    }
}
