namespace MyApp.Application.Identity.Queries.GetCurrentUser;

public sealed record GetCurrentUserResponse(
    Guid? Id,
    string? UserName,
    bool IsAuthenticated,
    IReadOnlyList<string> Roles);
