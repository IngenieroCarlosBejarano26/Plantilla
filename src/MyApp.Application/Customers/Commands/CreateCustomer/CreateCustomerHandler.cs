using MyApp.Application.Common.Interfaces;
using MyApp.Application.Common.Services;
using MyApp.Domain.Customers;
using MyApp.Domain.Customers.Repositories;
using MyApp.Domain.Customers.ValueObjects;
using MyApp.SharedKernel.Cqrs;
using MyApp.SharedKernel.Results;

namespace MyApp.Application.Customers.Commands.CreateCustomer;

public sealed class CreateCustomerHandler(
    ICustomerRepository customerRepository,
    ICurrentUserService currentUserService,
    IDomainEventPublisher domainEventPublisher,
    ICacheService cacheService) : ICommandHandler<CreateCustomerCommand, CreateCustomerResponse>
{
    public async Task<Result<CreateCustomerResponse>> HandleAsync(
        CreateCustomerCommand command,
        CancellationToken cancellationToken = default)
    {
        Customer? existing = await customerRepository.GetByEmailAsync(command.Email, cancellationToken);
        if (existing is not null)
            return Result.Failure<CreateCustomerResponse>(Error.Conflict("Customer.EmailExists", "A customer with this email already exists."));

        Email email;
        PhoneNumber? phone = null;

        try
        {
            email = Email.Create(command.Email);
            if (!string.IsNullOrWhiteSpace(command.Phone))
                phone = PhoneNumber.Create(command.Phone);
        }
        catch (ArgumentException ex)
        {
            return Result.Failure<CreateCustomerResponse>(Error.Validation("Customer.InvalidInput", ex.Message));
        }

        Customer customer = Customer.Create(command.FirstName, command.LastName, email, phone, currentUserService.UserId);
        await customerRepository.AddAsync(customer, cancellationToken);
        await domainEventPublisher.PublishAsync(customer.DomainEvents, cancellationToken);
        customer.ClearDomainEvents();

        await cacheService.RemoveByPrefixAsync("customers:list:", cancellationToken);

        return new CreateCustomerResponse(
            customer.Id,
            customer.FirstName,
            customer.LastName,
            customer.Email.Value,
            customer.PhoneNumber?.Value,
            customer.CreatedAtUtc);
    }
}
