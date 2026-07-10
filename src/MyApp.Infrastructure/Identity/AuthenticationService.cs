using Microsoft.AspNetCore.Identity;
using MyApp.Application.Common.Interfaces;
using MyApp.Domain.Identity;
using MyApp.SharedKernel.Results;

namespace MyApp.Infrastructure.Identity;

public sealed class AuthenticationService(
    UserManager<ApplicationUser> userManager,
    SignInManager<ApplicationUser> signInManager,
    IJwtTokenGenerator jwtTokenGenerator) : IAuthenticationService
{
    private const string DefaultRole = "User";

    public async Task<Result<RegisterResponse>> RegisterAsync(
        RegisterRequest request,
        CancellationToken cancellationToken = default)
    {
        ApplicationUser? existing = await userManager.FindByEmailAsync(request.Email);
        if (existing is not null)
            return Result.Failure<RegisterResponse>(Error.Conflict("Auth.EmailExists", "A user with this email already exists."));

        ApplicationUser user = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            UserName = request.Email,
            Email = request.Email,
            FirstName = request.FirstName.Trim(),
            LastName = request.LastName.Trim(),
            CreatedAtUtc = DateTime.UtcNow
        };

        IdentityResult createResult = await userManager.CreateAsync(user, request.Password);
        if (!createResult.Succeeded)
        {
            string message = string.Join("; ", createResult.Errors.Select(e => e.Description));
            return Result.Failure<RegisterResponse>(Error.Validation("Auth.RegistrationFailed", message));
        }

        IdentityResult roleResult = await userManager.AddToRoleAsync(user, DefaultRole);
        if (!roleResult.Succeeded)
        {
            string message = string.Join("; ", roleResult.Errors.Select(e => e.Description));
            return Result.Failure<RegisterResponse>(Error.Validation("Auth.RoleAssignmentFailed", message));
        }

        string token = await jwtTokenGenerator.GenerateTokenAsync(user, cancellationToken);

        return new RegisterResponse(user.Id, user.Email!, token);
    }

    public async Task<Result<LoginResponse>> LoginAsync(
        string email,
        string password,
        CancellationToken cancellationToken = default)
    {
        ApplicationUser? user = await userManager.FindByEmailAsync(email);
        if (user is null)
            return Result.Failure<LoginResponse>(Error.Unauthorized("Invalid email or password."));

        SignInResult signInResult = await signInManager.CheckPasswordSignInAsync(user, password, lockoutOnFailure: false);
        if (!signInResult.Succeeded)
            return Result.Failure<LoginResponse>(Error.Unauthorized("Invalid email or password."));

        string token = await jwtTokenGenerator.GenerateTokenAsync(user, cancellationToken);

        return new LoginResponse(user.Id, user.Email!, token);
    }
}
