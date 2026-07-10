using FluentAssertions;
using MyApp.Application.Orders.Commands.CreateOrder;
using MyApp.Application.Common.Interfaces;
using MyApp.Application.Common.Services;
using MyApp.Domain.Customers;
using MyApp.Domain.Customers.ValueObjects;
using MyApp.Domain.Customers.Repositories;
using MyApp.Domain.Orders.Repositories;
using MyApp.Domain.Products;
using MyApp.Domain.Orders.ValueObjects;
using MyApp.Domain.Products.Repositories;
using NSubstitute;
using MyApp.SharedKernel.Results;

namespace MyApp.UnitTests.Application.Orders;

public sealed class CreateOrderHandlerTests
{
    [Fact]
    public async Task HandleAsync_WhenCustomerNotFound_ReturnsFailure()
    {
        ICustomerRepository customerRepo = Substitute.For<ICustomerRepository>();
        customerRepo.GetByIdAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>()).Returns((Customer?)null);

        CreateOrderHandler handler = new CreateOrderHandler(
            Substitute.For<IOrderRepository>(),
            customerRepo,
            Substitute.For<IProductRepository>(),
            Substitute.For<ICurrentUserService>(),
            Substitute.For<IDomainEventPublisher>(),
            Substitute.For<ICacheService>());

        Result<CreateOrderResponse> result = await handler.HandleAsync(
            new CreateOrderCommand(Guid.NewGuid(), null, [new CreateOrderItemRequest(Guid.NewGuid(), 1)]),
            CancellationToken.None);

        result.IsFailure.Should().BeTrue();
    }

    [Fact]
    public async Task HandleAsync_WithValidData_ReturnsSuccess()
    {
        Customer customer = Customer.Create("John", "Doe", Email.Create("john@test.com"), null, null);
        Product product = Product.Create("Widget", "SKU-1", Money.Create(10), 100, null, null);

        ICustomerRepository customerRepo = Substitute.For<ICustomerRepository>();
        customerRepo.GetByIdAsync(customer.Id, Arg.Any<CancellationToken>()).Returns(customer);

        IProductRepository productRepo = Substitute.For<IProductRepository>();
        productRepo.GetByIdAsync(product.Id, Arg.Any<CancellationToken>()).Returns(product);

        IOrderRepository orderRepo = Substitute.For<IOrderRepository>();

        CreateOrderHandler handler = new CreateOrderHandler(
            orderRepo,
            customerRepo,
            productRepo,
            Substitute.For<ICurrentUserService>(),
            Substitute.For<IDomainEventPublisher>(),
            Substitute.For<ICacheService>());

        Result<CreateOrderResponse> result = await handler.HandleAsync(
            new CreateOrderCommand(customer.Id, "Notes", [new CreateOrderItemRequest(product.Id, 2)]),
            CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value.TotalAmount.Should().Be(20);
        await orderRepo.Received(1).AddAsync(Arg.Any<MyApp.Domain.Orders.Order>(), Arg.Any<CancellationToken>());
    }
}
