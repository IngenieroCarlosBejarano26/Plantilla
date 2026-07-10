namespace MyApp.Application.Identity.Commands.RegisterUser;

public sealed record RegisterUserResponse(Guid UserId, string Email, string Token);
