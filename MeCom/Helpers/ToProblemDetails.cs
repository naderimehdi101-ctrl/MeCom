namespace MeCom.Helpers;


public static class ResultExtensions
{
    public static IResult ToProblemDetails(this ResultBase result)
    {
        var primaryError = result.Errors.FirstOrDefault();

        var (statusCode, title) = primaryError switch
        {
            NotFoundError => (StatusCodes.Status404NotFound, "Not Found"),
            ValidationError => (StatusCodes.Status400BadRequest, "Validation Error"),
            ConflictError => (StatusCodes.Status409Conflict, "Conflict"),
            UnauthorizedError => (StatusCodes.Status401Unauthorized, "Unauthorized"),
            ForbiddenError => (StatusCodes.Status403Forbidden, "Forbidden"),
            InsufficientStockError => (StatusCodes.Status409Conflict, "Insufficient Stock"),
            PaymentFailedError => (StatusCodes.Status402PaymentRequired, "Payment Failed"),
            _ => (StatusCodes.Status400BadRequest, "Bad Request")
        };

        return Results.Problem(
            statusCode: statusCode,
            title: title,
            detail: primaryError?.Message ?? "An error occurred.",
            extensions: new Dictionary<string, object?>
            {
                ["errors"] = result.Errors.Select(e => e.Message).ToArray()
            });
    }
}

public sealed class NotFoundError(string resource, object id)
    : Error($"{resource} with ID '{id}' was not found.");
public sealed class ValidationError(string message) : Error(message);
public sealed class ConflictError(string message) : Error(message);
public sealed class UnauthorizedError(string message = "Unauthorized.") : Error(message);
public sealed class ForbiddenError(string message = "Forbidden.") : Error(message);
public sealed class InsufficientStockError(string sku, int requested, int available)
    : Error($"Insufficient stock for SKU '{sku}': requested {requested}, available {available}.");
public sealed class PaymentFailedError(string message) : Error(message);



