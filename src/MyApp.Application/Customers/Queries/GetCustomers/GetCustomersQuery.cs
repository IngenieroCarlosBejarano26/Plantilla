using MyApp.Application.Common.Behaviors;
using MyApp.SharedKernel.Constants;
using MyApp.SharedKernel.Cqrs;

namespace MyApp.Application.Customers.Queries.GetCustomers;

public sealed record GetCustomersQuery(int Page = 1, int PageSize = 20) : IQuery<GetCustomersResponse>, ICacheableQuery
{
    public string CacheKey => CacheKeys.CustomersList(Page, PageSize);
    public TimeSpan? CacheExpiration => TimeSpan.FromMinutes(1);
}
