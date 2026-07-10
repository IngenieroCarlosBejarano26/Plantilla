using MyApp.Application.Common.Behaviors;
using MyApp.SharedKernel.Constants;
using MyApp.SharedKernel.Cqrs;

namespace MyApp.Application.Orders.Queries.GetOrders;

public sealed record GetOrdersQuery(int Page = 1, int PageSize = 20) : IQuery<GetOrdersResponse>, ICacheableQuery
{
    public string CacheKey => CacheKeys.OrdersList(Page, PageSize);
    public TimeSpan? CacheExpiration => TimeSpan.FromMinutes(1);
}
