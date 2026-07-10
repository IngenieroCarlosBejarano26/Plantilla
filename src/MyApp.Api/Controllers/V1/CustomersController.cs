using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyApp.Api.Extensions;
using MyApp.Application.Customers.Commands.CreateCustomer;
using MyApp.Application.Customers.Commands.DeleteCustomer;
using MyApp.Application.Customers.Commands.UpdateCustomer;
using MyApp.Application.Customers.Queries.GetCustomer;
using MyApp.Application.Customers.Queries.GetCustomers;
using MyApp.SharedKernel.Constants;
using MyApp.SharedKernel.Cqrs;
using MyApp.SharedKernel.Results;

namespace MyApp.Api.Controllers.V1;

[Authorize(Policy = PolicyNames.RequireAuthenticatedUser)]
public sealed class CustomersController(
    ICommandDispatcher commandDispatcher,
    IQueryDispatcher queryDispatcher) : ApiControllerBase(commandDispatcher, queryDispatcher)
{
    [HttpGet]
    public async Task<IActionResult> GetCustomers([FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
    {
        Result<GetCustomersResponse> result = await QueryDispatcher.DispatchAsync(new GetCustomersQuery(page, pageSize), ct);
        return result.ToActionResult();
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetCustomer(Guid id, CancellationToken ct)
    {
        Result<GetCustomerResponse> result = await QueryDispatcher.DispatchAsync(new GetCustomerQuery(id), ct);
        return result.ToActionResult();
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateCustomerCommand command, CancellationToken ct)
    {
        Result<CreateCustomerResponse> result = await CommandDispatcher.DispatchAsync(command, ct);
        return result.ToCreatedResult("GetCustomer", "Customers", new { id = result.IsSuccess ? result.Value.Id : Guid.Empty });
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateCustomerCommand body, CancellationToken ct)
    {
        Result<UpdateCustomerResponse> result = await CommandDispatcher.DispatchAsync(body with { Id = id }, ct);
        return result.ToActionResult();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        Result<DeleteCustomerResponse> result = await CommandDispatcher.DispatchAsync(new DeleteCustomerCommand(id), ct);
        return result.ToActionResult(r => new OkObjectResult(r));
    }
}
