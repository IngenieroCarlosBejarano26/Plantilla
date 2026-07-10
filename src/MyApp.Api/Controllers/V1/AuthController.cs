using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyApp.Api.Extensions;
using MyApp.Application.Identity.Commands.Login;
using MyApp.Application.Identity.Commands.RegisterUser;
using MyApp.Application.Identity.Queries.GetCurrentUser;
using MyApp.SharedKernel.Constants;
using MyApp.SharedKernel.Cqrs;
using MyApp.SharedKernel.Results;

namespace MyApp.Api.Controllers.V1;

[AllowAnonymous]
public sealed class AuthController(
    ICommandDispatcher commandDispatcher,
    IQueryDispatcher queryDispatcher) : ApiControllerBase(commandDispatcher, queryDispatcher)
{
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterUserCommand command, CancellationToken ct)
    {
        Result<RegisterUserResponse> result = await CommandDispatcher.DispatchAsync(command, ct);
        return result.ToActionResult();
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginCommand command, CancellationToken ct)
    {
        Result<LoginResponse> result = await CommandDispatcher.DispatchAsync(command, ct);
        return result.ToActionResult();
    }

    [HttpGet("me")]
    [Authorize(Policy = PolicyNames.RequireAuthenticatedUser)]
    public async Task<IActionResult> GetCurrentUser(CancellationToken ct)
    {
        Result<GetCurrentUserResponse> result = await QueryDispatcher.DispatchAsync(new GetCurrentUserQuery(), ct);
        return result.ToActionResult();
    }
}
