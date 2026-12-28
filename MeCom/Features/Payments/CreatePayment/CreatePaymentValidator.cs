
namespace MeCom.Features.Payments.CreatePayment;

public sealed class CreatePaymentValidator : AbstractValidator<CreatePaymentRequest>
{
    public CreatePaymentValidator()
    {
        RuleFor(x => x.AmountCents).ValidAmountCents();
        RuleFor(x => x.Currency).ValidPaymentCurrency();
    }
}
