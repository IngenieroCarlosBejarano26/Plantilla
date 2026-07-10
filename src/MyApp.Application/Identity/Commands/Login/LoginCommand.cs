using MyApp.SharedKernel.Cqrs;

namespace MyApp.Application.Identity.Commands.Login;

public sealed record LoginCommand(string Email, string Password) : ICommand<LoginResponse>;
