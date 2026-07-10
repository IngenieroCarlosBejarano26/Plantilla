using MyApp.Application.Common.Behaviors;
using MyApp.SharedKernel.Constants;
using MyApp.SharedKernel.Cqrs;

namespace MyApp.Application.Products.Queries.GetProducts;

public sealed record GetProductsQuery(int Page = 1, int PageSize = 20) : IQuery<GetProductsResponse>, ICacheableQuery
{
    public string CacheKey => CacheKeys.ProductsList(Page, PageSize);
    public TimeSpan? CacheExpiration => TimeSpan.FromMinutes(1);
}
