using MyApp.Domain.Products;
using MyApp.Domain.Products.Repositories;
using MyApp.SharedKernel.Cqrs;
using MyApp.SharedKernel.Results;

namespace MyApp.Application.Products.Queries.GetProduct;

public sealed class GetProductHandler(IProductRepository productRepository)
    : IQueryHandler<GetProductQuery, GetProductResponse>
{
    public async Task<Result<GetProductResponse>> HandleAsync(
        GetProductQuery query,
        CancellationToken cancellationToken = default)
    {
        Product? product = await productRepository.GetByIdAsync(query.Id, cancellationToken);
        if (product is null)
            return Result.Failure<GetProductResponse>(Error.NotFound("Product", query.Id));

        return new GetProductResponse(
            product.Id,
            product.Name,
            product.Sku,
            product.Price.Amount,
            product.Stock,
            product.Description,
            product.IsActive,
            product.CreatedAtUtc,
            product.UpdatedAtUtc);
    }
}
