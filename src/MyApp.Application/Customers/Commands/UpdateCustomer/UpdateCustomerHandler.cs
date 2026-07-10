using MyApp.Application.Common.Interfaces;
using MyApp.Application.Common.Services;
using MyApp.Domain.Customers;
using MyApp.Domain.Customers.Repositories;
using MyApp.Domain.Customers.ValueObjects;
using MyApp.SharedKernel.Cqrs;
using MyApp.SharedKernel.Results;

namespace MyApp.Application.Customers.Commands.UpdateCustomer;

public sealed class UpdateCustomerHandler(
    ICustomerRepository customerRepository,
    ICurrentUserService currentUserService,
    IDomainEventPublisher domainEventPublisher,
    ICacheService cacheService) : ICommandHandler<UpdateCustomerCommand, UpdateCustomerResponse>
{
    public async Task<Result<UpdateCustomerResponse>> HandleAsync(
        UpdateCustomerCommand command,
        CancellationToken cancellationToken = default)
    {
        Customer? customer = await customerRepository.GetByIdAsync(command.Id, cancellationToken);
        if (customer is null)
            return Result.Failure<UpdateCustomerResponse>(Error.NotFound("Customer", command.Id));

        Customer? existing = await customerRepository.GetByEmailAsync(command.Email, cancellationToken);
        if (existing is not null && existing.Id != command.Id)
            return Result.Failure<UpdateCustomerResponse>(Error.Conflict("Customer.EmailExists", "A customer with this email already exists."));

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
            return Result.Failure<UpdateCustomerResponse>(Error.Validation("Customer.InvalidInput", ex.Message));
        }

        customer.Update(command.FirstName, command.LastName, email, phone, currentUserService.UserId);
        customerRepository.Update(customer);
        await domainEventPublisher.PublishAsync(customer.DomainEvents, cancellationToken);
        customer.ClearDomainEvents();

        await cacheService.RemoveAsync($"customer:{customer.Id}", cancellationToken);
        await cacheService.RemoveByPrefixAsync("customers:list:", cancellationToken);

        return new UpdateCustomerResponse(
            customer.Id,
            customer.FirstName,
            customer.LastName,
            customer.Email.Value,
            customer.PhoneNumber?.Value,
            customer.UpdatedAtUtc);
    }
}
