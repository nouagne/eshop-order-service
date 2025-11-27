using FluentValidation.Results;

namespace OrderService.API.Extensions;

public static class ValidationFailureExtensions
{
    public static IDictionary<string, string[]> ToErrorDictionary(this object? details)
    {
        if(details is IEnumerable<ValidationFailure> validationFailures)
            return validationFailures
                .GroupBy(failure => failure.PropertyName)
                .ToDictionary(group => group.Key, group => group.Select(failure => failure.ErrorMessage).ToArray());
        
        return new Dictionary<string, string[]>();
    }
}