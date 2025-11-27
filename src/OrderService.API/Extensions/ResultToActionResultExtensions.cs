using Microsoft.AspNetCore.Mvc;
using OrderService.Domain;

namespace OrderService.API.Extensions;

public static class ResultToActionResultExtensions
{
    public static IActionResult ToActionResult(this Result result)
    {
        if(result.IsSuccess)
            return new NoContentResult();

        var e = result.Error;

        return e.Code switch
        {
            "validation" => new BadRequestObjectResult(new ValidationProblemDetails
            {
                Title = e.Message,
                Status = StatusCodes.Status400BadRequest,
                Errors = e.Details.ToErrorDictionary()
            }),

            _ => new ObjectResult(new ProblemDetails
            {
                Title = "Unexpected error",
                Status = StatusCodes.Status500InternalServerError,
                Detail = e.Message
            })
        };
    }
    
    public static IActionResult ToActionResult<T>(this Result<T> result,
        string? createdAtRouteName = null,
        object? routeValues = null)
    {

        if (result.IsSuccess)
        {
            // 🔹 Si on a un nom de route = CreatedAtRoute
            if (createdAtRouteName is not null)
            {
                return new CreatedAtRouteResult(
                    createdAtRouteName,
                    routeValues ?? new { id = result.Value },
                    result.Value);
            }
            return new OkObjectResult(result.Value);
        }

        return ((Result)result).ToActionResult();
    }
}