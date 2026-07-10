using MyApp.Application.Common.Behaviors;
using MyApp.SharedKernel.Constants;
using MyApp.SharedKernel.Cqrs;

namespace MyApp.Application.Products.Queries.GetProduct;

public sealed record GetProductQuery(Guid Id) : IQuery<GetProductResponse>, ICacheableQuery
{
    public string CacheKey => CacheKeys.Product(Id);
    public TimeSpan? CacheExpiration => TimeSpan.FromMinutes(5);
}
