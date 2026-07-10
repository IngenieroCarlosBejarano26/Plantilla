using MyApp.Application.Common.Interfaces;
using MyApp.SharedKernel.Constants;
using MyApp.Application.Common.Services;
using MyApp.Domain.Orders.Repositories;
using MyApp.SharedKernel.Cqrs;
using MyApp.SharedKernel.Results;
using MyApp.Domain.Orders;

namespace MyApp.Application.Orders.Commands.UpdateOrder;

public sealed class UpdateOrderHandler(
    IOrderRepository orderRepository,
    ICurrentUserService currentUserService,
    IDomainEventPublisher domainEventPublisher,
    ICacheService cacheService) : ICommandHandler<UpdateOrderCommand, UpdateOrderResponse>
{
    public async Task<Result<UpdateOrderResponse>> HandleAsync(
        UpdateOrderCommand command,
        CancellationToken cancellationToken = default)
    {
        Order? order = await orderRepository.GetByIdAsync(command.Id, cancellationToken);
        if (order is null)
            return Result.Failure<UpdateOrderResponse>(Error.NotFound("Order", command.Id));

        order.UpdateDetails(command.Notes, currentUserService.UserId);
        orderRepository.Update(order);
        await domainEventPublisher.PublishAsync(order.DomainEvents, cancellationToken);
        order.ClearDomainEvents();

        await cacheService.RemoveAsync(CacheKeys.Order(order.Id), cancellationToken);
        await cacheService.RemoveByPrefixAsync(CacheKeys.OrdersListPrefix, cancellationToken);

        return new UpdateOrderResponse(
            order.Id,
            order.OrderNumber.Value,
            order.Status.Name,
            order.Notes,
            order.UpdatedAtUtc);
    }
}
