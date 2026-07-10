using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyApp.Api.Extensions;
using MyApp.Application.Products.Commands.CreateProduct;
using MyApp.Application.Products.Commands.DeleteProduct;
using MyApp.Application.Products.Commands.UpdateProduct;
using MyApp.Application.Products.Queries.GetProduct;
using MyApp.Application.Products.Queries.GetProducts;
using MyApp.SharedKernel.Constants;
using MyApp.SharedKernel.Cqrs;
using MyApp.SharedKernel.Results;

namespace MyApp.Api.Controllers.V1;

[Authorize(Policy = PolicyNames.RequireAuthenticatedUser)]
public sealed class ProductsController(
    ICommandDispatcher commandDispatcher,
    IQueryDispatcher queryDispatcher) : ApiControllerBase(commandDispatcher, queryDispatcher)
{
    [HttpGet]
    public async Task<IActionResult> GetProducts([FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
    {
        Result<GetProductsResponse> result = await QueryDispatcher.DispatchAsync(new GetProductsQuery(page, pageSize), ct);
        return result.ToActionResult();
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetProduct(Guid id, CancellationToken ct)
    {
        Result<GetProductResponse> result = await QueryDispatcher.DispatchAsync(new GetProductQuery(id), ct);
        return result.ToActionResult();
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateProductCommand command, CancellationToken ct)
    {
        Result<CreateProductResponse> result = await CommandDispatcher.DispatchAsync(command, ct);
        return result.ToCreatedResult("GetProduct", "Products", new { id = result.IsSuccess ? result.Value.Id : Guid.Empty });
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateProductCommand body, CancellationToken ct)
    {
        Result<UpdateProductResponse> result = await CommandDispatcher.DispatchAsync(body with { Id = id }, ct);
        return result.ToActionResult();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        Result<DeleteProductResponse> result = await CommandDispatcher.DispatchAsync(new DeleteProductCommand(id), ct);
        return result.ToActionResult(r => new OkObjectResult(r));
    }
}
