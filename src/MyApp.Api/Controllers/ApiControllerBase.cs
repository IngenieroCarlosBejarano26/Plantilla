using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyApp.SharedKernel.Constants;
using MyApp.SharedKernel.Cqrs;

namespace MyApp.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[Authorize(Policy = PolicyNames.RequireAuthenticatedUser)]
public abstract class ApiControllerBase : ControllerBase
{
    protected readonly ICommandDispatcher CommandDispatcher;
    protected readonly IQueryDispatcher QueryDispatcher;

    protected ApiControllerBase(
        ICommandDispatcher commandDispatcher,
        IQueryDispatcher queryDispatcher)
    {
        CommandDispatcher = commandDispatcher;
        QueryDispatcher = queryDispatcher;
    }
}
