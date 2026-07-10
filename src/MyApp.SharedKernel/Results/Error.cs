namespace MyApp.SharedKernel.Results;

public sealed record Error(string Code, string Message, ErrorType Type)
{
    public static Error None => new(string.Empty, string.Empty, ErrorType.Unexpected);

    public static Error Validation(string code, string message) =>
        new(code, message, ErrorType.Validation);

    public static Error NotFound(string resource, object key) =>
        new($"{resource}.NotFound", $"{resource} with key '{key}' was not found.", ErrorType.NotFound);

    public static Error Conflict(string code, string message) =>
        new(code, message, ErrorType.Conflict);

    public static Error Unauthorized(string message = "Unauthorized access.") =>
        new("Auth.Unauthorized", message, ErrorType.Unauthorized);

    public static Error Forbidden(string message = "Forbidden access.") =>
        new("Auth.Forbidden", message, ErrorType.Forbidden);

    public static Error Unexpected(string message) =>
        new("General.Unexpected", message, ErrorType.Unexpected);

    public static Error FromException(Exception exception) =>
        Unexpected(exception.Message);
}
