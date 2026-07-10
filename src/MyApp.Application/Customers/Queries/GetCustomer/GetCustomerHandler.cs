using MyApp.Domain.Customers;
using MyApp.Domain.Customers.Repositories;
using MyApp.SharedKernel.Cqrs;
using MyApp.SharedKernel.Results;

namespace MyApp.Application.Customers.Queries.GetCustomer;

public sealed class GetCustomerHandler(ICustomerRepository customerRepository)
    : IQueryHandler<GetCustomerQuery, GetCustomerResponse>
{
    public async Task<Result<GetCustomerResponse>> HandleAsync(
        GetCustomerQuery query,
        CancellationToken cancellationToken = default)
    {
        Customer? customer = await customerRepository.GetByIdAsync(query.Id, cancellationToken);
        if (customer is null)
            return Result.Failure<GetCustomerResponse>(Error.NotFound("Customer", query.Id));

        return new GetCustomerResponse(
            customer.Id,
            customer.FirstName,
            customer.LastName,
            customer.Email.Value,
            customer.PhoneNumber?.Value,
            customer.IsActive,
            customer.CreatedAtUtc,
            customer.UpdatedAtUtc);
    }
}
