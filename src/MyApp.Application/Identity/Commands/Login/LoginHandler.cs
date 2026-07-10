using MyApp.Application.Common.Interfaces;
using MyApp.SharedKernel.Cqrs;
using MyApp.SharedKernel.Results;

namespace MyApp.Application.Identity.Commands.Login;

public sealed class LoginHandler(IAuthenticationService authenticationService)
    : ICommandHandler<LoginCommand, LoginResponse>
{
    public async Task<Result<LoginResponse>> HandleAsync(
        LoginCommand command,
        CancellationToken cancellationToken = default)
    {
        Result<Common.Interfaces.LoginResponse> result = await authenticationService.LoginAsync(command.Email, command.Password, cancellationToken);

        if (result.IsFailure)
            return Result.Failure<LoginResponse>(result.Error);

        return new LoginResponse(result.Value.UserId, result.Value.Email, result.Value.Token);
    }
}
