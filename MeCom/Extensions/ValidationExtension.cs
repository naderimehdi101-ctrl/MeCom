namespace MeCom.Extensions;

public static class ProductValidationExtensions
{
    public static IRuleBuilderOptions<T, string> ValidName<T>(
        this IRuleBuilder<T, string> ruleBuilder)
        => ruleBuilder
            .NotEmpty().WithMessage("Name is required.")
            .MinimumLength(2).WithMessage("Name must be at least 2 characters.")
            .MaximumLength(100).WithMessage("Name must not exceed 100 characters.");

    public static IRuleBuilderOptions<T, string> ValidSku<T>(
        this IRuleBuilder<T, string> ruleBuilder)
        => ruleBuilder
            .NotEmpty().WithMessage("SKU is required.")
            .MinimumLength(3).WithMessage("SKU must be at least 3 characters.")
            .MaximumLength(40).WithMessage("SKU must not exceed 40 characters.")
            .Matches("^[A-Za-z0-9-]+$")
            .WithMessage("SKU can only contain letters, numbers, and hyphens.");

    public static IRuleBuilderOptions<T, long> ValidPriceCents<T>(
        this IRuleBuilder<T, long> ruleBuilder)
        => ruleBuilder
            .GreaterThan(0).WithMessage("Price must be greater than 0 cents.")
            .LessThanOrEqualTo(100_000_000).WithMessage("Price exceeds maximum allowed amount.");

    public static IRuleBuilderOptions<T, string> ValidCurrency<T>(
        this IRuleBuilder<T, string> ruleBuilder)
        => ruleBuilder
            .NotEmpty().WithMessage("Currency is required.")
            .Length(3).WithMessage("Currency must be a 3-letter ISO code.")
            .Matches("^[A-Za-z]{3}$").WithMessage("Currency must contain only letters.");

    public static IRuleBuilderOptions<T, int> ValidStockQuantity<T>(
        this IRuleBuilder<T, int> ruleBuilder)
        => ruleBuilder
            .GreaterThanOrEqualTo(0).WithMessage("Stock quantity cannot be negative.");

    public static IRuleBuilderOptions<T, Guid> ValidId<T>(
        this IRuleBuilder<T, Guid> ruleBuilder)
        => ruleBuilder
            .NotEmpty().WithMessage("Id is required.");
}

public static class CartValidationExtensions
{
    public const int MaxItemQuantity = 99;

    public static IRuleBuilderOptions<T, Guid> ValidCartId<T>(
        this IRuleBuilder<T, Guid> ruleBuilder)
        => ruleBuilder
            .NotEmpty().WithMessage("Cart id is required.");

    public static IRuleBuilderOptions<T, Guid> ValidCartItemId<T>(
        this IRuleBuilder<T, Guid> ruleBuilder)
        => ruleBuilder
            .NotEmpty().WithMessage("Cart item id is required.");

    public static IRuleBuilderOptions<T, Guid> ValidUserId<T>(
        this IRuleBuilder<T, Guid> ruleBuilder)
        => ruleBuilder
            .NotEmpty().WithMessage("User id is required.");

    public static IRuleBuilderOptions<T, Guid> ValidProductId<T>(
        this IRuleBuilder<T, Guid> ruleBuilder)
        => ruleBuilder
            .NotEmpty().WithMessage("Product id is required.");

    public static IRuleBuilderOptions<T, int> ValidCartQuantity<T>(
        this IRuleBuilder<T, int> ruleBuilder)
        => ruleBuilder
            .InclusiveBetween(1, MaxItemQuantity)
            .WithMessage($"Quantity must be between 1 and {MaxItemQuantity}.");
}

public static class OrderValidationExtensions
{
    public static IRuleBuilderOptions<T, Guid> ValidOrderId<T>(
        this IRuleBuilder<T, Guid> ruleBuilder)
        => ruleBuilder
            .NotEmpty().WithMessage("Order id is required.");

    public static IRuleBuilderOptions<T, Guid> ValidOrderItemId<T>(
        this IRuleBuilder<T, Guid> ruleBuilder)
        => ruleBuilder
            .NotEmpty().WithMessage("Order item id is required.");

    public static IRuleBuilderOptions<T, OrderStatus> ValidOrderStatus<T>(
        this IRuleBuilder<T, OrderStatus> ruleBuilder)
        => ruleBuilder
            .IsInEnum().WithMessage("Invalid order status.");

    public static IRuleBuilderOptions<T, long> ValidTotalCents<T>(
        this IRuleBuilder<T, long> ruleBuilder)
        => ruleBuilder
            .GreaterThan(0).WithMessage("Total amount must be greater than 0.");

    public static IRuleBuilderOptions<T, int> ValidOrderQuantity<T>(
        this IRuleBuilder<T, int> ruleBuilder)
        => ruleBuilder
            .InclusiveBetween(1, CartValidationExtensions.MaxItemQuantity)
            .WithMessage($"Quantity must be between 1 and {CartValidationExtensions.MaxItemQuantity}.");
}

public static class UserValidationExtensions
{
    public static IRuleBuilderOptions<T, string> ValidEmail<T>(
        this IRuleBuilder<T, string> ruleBuilder)
        => ruleBuilder
            .NotEmpty().WithMessage("Email is required.")
            .EmailAddress().WithMessage("Invalid email format.")
            .MaximumLength(254).WithMessage("Email must not exceed 254 characters.");

    public static IRuleBuilderOptions<T, string> ValidPassword<T>(
        this IRuleBuilder<T, string> ruleBuilder)
        => ruleBuilder
            .NotEmpty().WithMessage("Password is required.")
            .MinimumLength(8).WithMessage("Password must be at least 8 characters.")
            .MaximumLength(100).WithMessage("Password must not exceed 100 characters.");

    public static IRuleBuilderOptions<T, Role> ValidRole<T>(
        this IRuleBuilder<T, Role> ruleBuilder)
        => ruleBuilder
            .IsInEnum().WithMessage("Invalid role.");
}

public static class PaymentValidationExtensions
{
    public static IRuleBuilderOptions<T, Guid> ValidPaymentId<T>(
        this IRuleBuilder<T, Guid> ruleBuilder)
        => ruleBuilder
            .NotEmpty().WithMessage("Payment id is required.");

    public static IRuleBuilderOptions<T, long> ValidAmountCents<T>(
        this IRuleBuilder<T, long> ruleBuilder)
        => ruleBuilder
            .GreaterThan(0).WithMessage("Amount must be greater than 0 cents.")
            .LessThanOrEqualTo(100_000_000).WithMessage("Amount exceeds maximum allowed amount.");

    public static IRuleBuilderOptions<T, string> ValidPaymentCurrency<T>(
        this IRuleBuilder<T, string> ruleBuilder)
        => ruleBuilder
            .NotEmpty().WithMessage("Currency is required.")
            .Length(3).WithMessage("Currency must be a 3-letter ISO code.")
            .Matches("^[A-Za-z]{3}$").WithMessage("Currency must contain only letters.");

    public static IRuleBuilderOptions<T, PaymentStatus> ValidPaymentStatus<T>(
        this IRuleBuilder<T, PaymentStatus> ruleBuilder)
        => ruleBuilder
            .IsInEnum().WithMessage("Invalid payment status.");
}



public sealed class ValidationFilter<TRequest>(IValidator<TRequest> validator) : IEndpointFilter
    where TRequest : class
{
    public async ValueTask<object?> InvokeAsync(
        EndpointFilterInvocationContext context,
        EndpointFilterDelegate next)
    {
        var request = context.Arguments.OfType<TRequest>().FirstOrDefault();
        if (request is null)
            return await next(context);

        var validationResult = await validator.ValidateAsync(
            request,
            context.HttpContext.RequestAborted);

        if (!validationResult.IsValid)
        {
            var errors = validationResult.Errors
                .GroupBy(error => error.PropertyName)
                .ToDictionary(
                    group => group.Key,
                    group => group.Select(error => error.ErrorMessage).ToArray());

            return Results.ValidationProblem(errors);
        }

        return await next(context);
    }
}

