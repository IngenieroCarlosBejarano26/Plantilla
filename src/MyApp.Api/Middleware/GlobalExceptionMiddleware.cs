using System.Text.Json;
using MyApp.SharedKernel.Constants;
using MyApp.SharedKernel.Exceptions;
using MyApp.SharedKernel.Results;

namespace MyApp.Api.Middleware;

public sealed class GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context).ConfigureAwait(false);
        }
        catch (Exception exception)
        {
            await HandleExceptionAsync(context, exception).ConfigureAwait(false);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        string correlationId = context.Items.TryGetValue(CorrelationIdConstants.ItemKey, out object? value)
            ? value?.ToString() ?? Guid.NewGuid().ToString()
            : Guid.NewGuid().ToString();

        logger.LogError(
            exception,
            "Unhandled exception occurred. CorrelationId: {CorrelationId}",
            correlationId);

        (int statusCode, Error? error) = MapException(exception);

        context.Response.ContentType = "application/problem+json";
        context.Response.StatusCode = statusCode;

        await context.Response
            .WriteAsync(JsonSerializer.Serialize(new
            {
                type = error.Code,
                title = error.Message,
                status = statusCode,
                correlationId,
                detail = exception.Message
            }, JsonOptions))
            .ConfigureAwait(false);
    }

    private static (int StatusCode, Error Error) MapException(Exception exception) =>
        exception switch
        {
            ValidationException validationException => (
                StatusCodes.Status400BadRequest,
                Error.Validation("Validation.Error", validationException.Message)),

            NotFoundException notFoundException => (
                StatusCodes.Status404NotFound,
                Error.NotFound(notFoundException.Resource, notFoundException.Key)),

            ConflictException conflictException => (
                StatusCodes.Status409Conflict,
                Error.Conflict("Conflict.Error", conflictException.Message)),

            UnauthorizedAccessException => (
                StatusCodes.Status401Unauthorized,
                Error.Unauthorized()),

            _ => (
                StatusCodes.Status500InternalServerError,
                Error.Unexpected("An unexpected error occurred."))
        };
}
