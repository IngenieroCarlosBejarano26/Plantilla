namespace MyApp.Application.Identity.Commands.Login;

public sealed record LoginResponse(Guid UserId, string Email, string Token);
