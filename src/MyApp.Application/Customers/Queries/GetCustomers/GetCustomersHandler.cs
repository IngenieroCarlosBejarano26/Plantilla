using MyApp.Domain.Customers.Repositories;
using MyApp.SharedKernel.Cqrs;
using MyApp.SharedKernel.Results;

namespace MyApp.Application.Customers.Queries.GetCustomers;

public sealed class GetCustomersHandler(ICustomerRepository customerRepository)
    : IQueryHandler<GetCustomersQuery, GetCustomersResponse>
{
    public async Task<Result<GetCustomersResponse>> HandleAsync(
        GetCustomersQuery query,
        CancellationToken cancellationToken = default)
    {
        (IReadOnlyList<Domain.Customers.Customer>? customers, int total) = await customerRepository.GetPagedAsync(query.Page, query.PageSize, cancellationToken);

        List<CustomerListItemResponse> items = customers.Select(c => new CustomerListItemResponse(
            c.Id, c.FirstName, c.LastName, c.Email.Value, c.PhoneNumber?.Value, c.IsActive, c.CreatedAtUtc)).ToList();

        int totalPages = (int)Math.Ceiling(total / (double)query.PageSize);

        return new GetCustomersResponse(items, query.Page, query.PageSize, total, totalPages);
    }
}
