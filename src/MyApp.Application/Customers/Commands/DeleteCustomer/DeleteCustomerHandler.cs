using MyApp.Application.Common.Interfaces;
using MyApp.Application.Common.Services;
using MyApp.Domain.Customers;
using MyApp.Domain.Customers.Repositories;
using MyApp.SharedKernel.Cqrs;
using MyApp.SharedKernel.Results;

namespace MyApp.Application.Customers.Commands.DeleteCustomer;

public sealed class DeleteCustomerHandler(
    ICustomerRepository customerRepository,
    ICurrentUserService currentUserService,
    IDomainEventPublisher domainEventPublisher,
    ICacheService cacheService) : ICommandHandler<DeleteCustomerCommand, DeleteCustomerResponse>
{
    public async Task<Result<DeleteCustomerResponse>> HandleAsync(
        DeleteCustomerCommand command,
        CancellationToken cancellationToken = default)
    {
        Customer? customer = await customerRepository.GetByIdAsync(command.Id, cancellationToken);
        if (customer is null)
            return Result.Failure<DeleteCustomerResponse>(Error.NotFound("Customer", command.Id));

        customer.Deactivate(currentUserService.UserId);
        customer.MarkDeleted();
        await domainEventPublisher.PublishAsync(customer.DomainEvents, cancellationToken);
        customerRepository.Remove(customer);
        customer.ClearDomainEvents();

        await cacheService.RemoveAsync($"customer:{customer.Id}", cancellationToken);
        await cacheService.RemoveByPrefixAsync("customers:list:", cancellationToken);

        return new DeleteCustomerResponse(customer.Id, customer.Email.Value);
    }
}
