using MyApp.SharedKernel.Cqrs;

namespace MyApp.Application.Identity.Commands.RegisterUser;

public sealed record RegisterUserCommand(
    string Email,
    string Password,
    string FirstName,
    string LastName) : ICommand<RegisterUserResponse>;
