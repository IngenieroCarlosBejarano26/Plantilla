using MyApp.SharedKernel.Results;

namespace MyApp.Application.Common.Interfaces;

public sealed record RegisterRequest(string Email, string Password, string FirstName, string LastName);

public sealed record RegisterResponse(Guid UserId, string Email, string Token);

public sealed record LoginResponse(Guid UserId, string Email, string Token);

public interface IAuthenticationService
{
    Task<Result<LoginResponse>> LoginAsync(string email, string password, CancellationToken cancellationToken = default);

    Task<Result<RegisterResponse>> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken = default);
}
