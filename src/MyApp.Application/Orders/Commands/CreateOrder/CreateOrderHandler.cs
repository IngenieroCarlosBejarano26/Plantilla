using MyApp.Application.Common.Interfaces;
using MyApp.SharedKernel.Constants;
using MyApp.Application.Common.Services;
using MyApp.Domain.Customers.Repositories;
using MyApp.Domain.Orders;
using MyApp.Domain.Orders.Repositories;
using MyApp.Domain.Products.Repositories;
using MyApp.SharedKernel.Cqrs;
using MyApp.SharedKernel.Results;
using MyApp.Domain.Customers;
using MyApp.Domain.Products;

namespace MyApp.Application.Orders.Commands.CreateOrder;

public sealed class CreateOrderHandler(
    IOrderRepository orderRepository,
    ICustomerRepository customerRepository,
    IProductRepository productRepository,
    ICurrentUserService currentUserService,
    IDomainEventPublisher domainEventPublisher,
    ICacheService cacheService) : ICommandHandler<CreateOrderCommand, CreateOrderResponse>
{
    public async Task<Result<CreateOrderResponse>> HandleAsync(
        CreateOrderCommand command,
        CancellationToken cancellationToken = default)
    {
        Customer? customer = await customerRepository.GetByIdAsync(command.CustomerId, cancellationToken);
        if (customer is null)
            return Result.Failure<CreateOrderResponse>(Error.NotFound("Customer", command.CustomerId));

        Order order = Order.Create(command.CustomerId, command.Notes, currentUserService.UserId);

        foreach (CreateOrderItemRequest item in command.Items)
        {
            Product? product = await productRepository.GetByIdAsync(item.ProductId, cancellationToken);
            if (product is null)
                return Result.Failure<CreateOrderResponse>(Error.NotFound("Product", item.ProductId));

            if (!product.IsActive)
                return Result.Failure<CreateOrderResponse>(Error.Conflict("Product.Inactive", $"Product '{product.Name}' is inactive."));

            order.AddItem(product.Id, product.Name, item.Quantity, product.Price);
            product.ReduceStock(item.Quantity);
            productRepository.Update(product);
        }

        order.Confirm(currentUserService.UserId);
        await orderRepository.AddAsync(order, cancellationToken);
        await domainEventPublisher.PublishAsync(order.DomainEvents, cancellationToken);
        order.ClearDomainEvents();

        await cacheService.RemoveByPrefixAsync(CacheKeys.OrdersListPrefix, cancellationToken);

        return new CreateOrderResponse(
            order.Id,
            order.OrderNumber.Value,
            order.CustomerId,
            order.Status.Name,
            order.TotalAmount.Amount,
            order.CreatedAtUtc);
    }
}
