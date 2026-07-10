using Microsoft.AspNetCore.Mvc;
using MyApp.SharedKernel.Results;

namespace MyApp.Api.Extensions;

public static class ResultExtensions
{
    public static IActionResult ToActionResult(this Result result) =>
        result.IsSuccess
            ? new NoContentResult()
            : MapFailure(result.Error);

    public static IActionResult ToActionResult<T>(this Result<T> result, Func<T, IActionResult>? onSuccess = null)
    {
        if (result.IsFailure)
        {
            return MapFailure(result.Error);
        }

        return onSuccess?.Invoke(result.Value) ?? new OkObjectResult(result.Value);
    }

    public static IActionResult ToCreatedResult<T>(
        this Result<T> result,
        string actionName,
        string controllerName,
        object routeValues) =>
        result.IsSuccess
            ? new CreatedAtActionResult(actionName, controllerName, routeValues, result.Value)
            : MapFailure(result.Error);

    private static IActionResult MapFailure(Error error) =>
        error.Type switch
        {
            ErrorType.Validation => new BadRequestObjectResult(CreateProblem(error, StatusCodes.Status400BadRequest)),
            ErrorType.NotFound => new NotFoundObjectResult(CreateProblem(error, StatusCodes.Status404NotFound)),
            ErrorType.Conflict => new ConflictObjectResult(CreateProblem(error, StatusCodes.Status409Conflict)),
            ErrorType.Unauthorized => new UnauthorizedObjectResult(CreateProblem(error, StatusCodes.Status401Unauthorized)),
            ErrorType.Forbidden => new ObjectResult(CreateProblem(error, StatusCodes.Status403Forbidden))
            {
                StatusCode = StatusCodes.Status403Forbidden
            },
            _ => new ObjectResult(CreateProblem(error, StatusCodes.Status500InternalServerError))
            {
                StatusCode = StatusCodes.Status500InternalServerError
            }
        };

    private static object CreateProblem(Error error, int statusCode) => new
    {
        type = error.Code,
        title = error.Message,
        status = statusCode
    };
}
