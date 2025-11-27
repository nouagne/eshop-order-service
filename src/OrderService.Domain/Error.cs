namespace OrderService.Domain;

public record Error(string Code, string Message, object? Details = null)
{
    public static readonly Error None = new("Error.None", string.Empty);
    public static readonly Error NullValue = new("Error.NullValue", "A null value was provided.");
    public static readonly Error InvalidQantity = new("Error.InvalidQantity", string.Empty);
    public static readonly Error InvalidUnitPrice = new("Error.InvalidUnitPrice", string.Empty);

    public static Error NotFound(string message, object? details = null)
        => new("Error.NotFound", message, details);
    public static Error Validation(string message, object? details = null)
        => new("validation", message, details);
}
