using MyApp.Application.Common.Interfaces;
using MyApp.SharedKernel.Cqrs;
using MyApp.SharedKernel.Results;

namespace MyApp.Application.Identity.Commands.RegisterUser;

public sealed class RegisterUserHandler(IAuthenticationService authenticationService)
    : ICommandHandler<RegisterUserCommand, RegisterUserResponse>
{
    public async Task<Result<RegisterUserResponse>> HandleAsync(
        RegisterUserCommand command,
        CancellationToken cancellationToken = default)
    {
        Result<RegisterResponse> result = await authenticationService.RegisterAsync(
            new RegisterRequest(command.Email, command.Password, command.FirstName, command.LastName),
            cancellationToken);

        if (result.IsFailure)
            return Result.Failure<RegisterUserResponse>(result.Error);

        return new RegisterUserResponse(result.Value.UserId, result.Value.Email, result.Value.Token);
    }
}
