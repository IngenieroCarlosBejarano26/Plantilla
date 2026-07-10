using MyApp.Application.Common.Behaviors;
using MyApp.SharedKernel.Constants;
using MyApp.SharedKernel.Cqrs;

namespace MyApp.Application.Orders.Queries.GetOrder;

public sealed record GetOrderQuery(Guid Id) : IQuery<GetOrderResponse>, ICacheableQuery
{
    public string CacheKey => CacheKeys.Order(Id);
    public TimeSpan? CacheExpiration => TimeSpan.FromMinutes(5);
}
