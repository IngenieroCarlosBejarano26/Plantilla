using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyApp.Api.Extensions;
using MyApp.Application.Orders.Commands.CreateOrder;
using MyApp.Application.Orders.Commands.DeleteOrder;
using MyApp.Application.Orders.Commands.UpdateOrder;
using MyApp.Application.Orders.Queries.GetOrder;
using MyApp.Application.Orders.Queries.GetOrders;
using MyApp.SharedKernel.Constants;
using MyApp.SharedKernel.Cqrs;
using MyApp.SharedKernel.Results;

namespace MyApp.Api.Controllers.V1;

[Authorize(Policy = PolicyNames.RequireAuthenticatedUser)]
public sealed class OrdersController(
    ICommandDispatcher commandDispatcher,
    IQueryDispatcher queryDispatcher) : ApiControllerBase(commandDispatcher, queryDispatcher)
{
    [HttpGet]
    public async Task<IActionResult> GetOrders([FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
    {
        Result<GetOrdersResponse> result = await QueryDispatcher.DispatchAsync(new GetOrdersQuery(page, pageSize), ct);
        return result.ToActionResult();
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetOrder(Guid id, CancellationToken ct)
    {
        Result<GetOrderResponse> result = await QueryDispatcher.DispatchAsync(new GetOrderQuery(id), ct);
        return result.ToActionResult();
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateOrderCommand command, CancellationToken ct)
    {
        Result<CreateOrderResponse> result = await CommandDispatcher.DispatchAsync(command, ct);
        return result.ToCreatedResult("GetOrder", "Orders", new { id = result.IsSuccess ? result.Value.Id : Guid.Empty });
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateOrderRequest request, CancellationToken ct)
    {
        Result<UpdateOrderResponse> result = await CommandDispatcher.DispatchAsync(new UpdateOrderCommand(id, request.Notes), ct);
        return result.ToActionResult();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        Result<DeleteOrderResponse> result = await CommandDispatcher.DispatchAsync(new DeleteOrderCommand(id), ct);
        return result.ToActionResult(r => new OkObjectResult(r));
    }
}

public sealed record UpdateOrderRequest(string? Notes);
