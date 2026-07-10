using MyApp.Application.Common.Services;
using MyApp.Domain.Orders.Repositories;
using MyApp.Application.Common.Interfaces;
using MyApp.SharedKernel.Constants;
using MyApp.SharedKernel.Cqrs;
using MyApp.SharedKernel.Results;
using MyApp.Domain.Orders;

namespace MyApp.Application.Orders.Commands.DeleteOrder;

public sealed class DeleteOrderHandler(
    IOrderRepository orderRepository,
    IDomainEventPublisher domainEventPublisher,
    ICacheService cacheService) : ICommandHandler<DeleteOrderCommand, DeleteOrderResponse>
{
    public async Task<Result<DeleteOrderResponse>> HandleAsync(
        DeleteOrderCommand command,
        CancellationToken cancellationToken = default)
    {
        Order? order = await orderRepository.GetByIdAsync(command.Id, cancellationToken);
        if (order is null)
            return Result.Failure<DeleteOrderResponse>(Error.NotFound("Order", command.Id));

        order.Cancel(null);
        order.MarkDeleted();
        await domainEventPublisher.PublishAsync(order.DomainEvents, cancellationToken);
        orderRepository.Remove(order);
        order.ClearDomainEvents();

        await cacheService.RemoveAsync(CacheKeys.Order(order.Id), cancellationToken);
        await cacheService.RemoveByPrefixAsync(CacheKeys.OrdersListPrefix, cancellationToken);

        return new DeleteOrderResponse(order.Id, order.OrderNumber.Value);
    }
}
