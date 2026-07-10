using MyApp.Domain.Products.Repositories;
using MyApp.SharedKernel.Cqrs;
using MyApp.SharedKernel.Results;

namespace MyApp.Application.Products.Queries.GetProducts;

public sealed class GetProductsHandler(IProductRepository productRepository)
    : IQueryHandler<GetProductsQuery, GetProductsResponse>
{
    public async Task<Result<GetProductsResponse>> HandleAsync(
        GetProductsQuery query,
        CancellationToken cancellationToken = default)
    {
        (IReadOnlyList<Domain.Products.Product>? products, int total) = await productRepository.GetPagedAsync(query.Page, query.PageSize, cancellationToken);

        List<ProductListItemResponse> items = products.Select(p => new ProductListItemResponse(
            p.Id, p.Name, p.Sku, p.Price.Amount, p.Stock, p.IsActive, p.CreatedAtUtc)).ToList();

        int totalPages = (int)Math.Ceiling(total / (double)query.PageSize);

        return new GetProductsResponse(items, query.Page, query.PageSize, total, totalPages);
    }
}
