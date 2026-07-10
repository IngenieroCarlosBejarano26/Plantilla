using MyApp.Application.Common.Behaviors;
using MyApp.SharedKernel.Constants;
using MyApp.SharedKernel.Cqrs;

namespace MyApp.Application.Customers.Queries.GetCustomer;

public sealed record GetCustomerQuery(Guid Id) : IQuery<GetCustomerResponse>, ICacheableQuery
{
    public string CacheKey => CacheKeys.Customer(Id);
    public TimeSpan? CacheExpiration => TimeSpan.FromMinutes(5);
}
