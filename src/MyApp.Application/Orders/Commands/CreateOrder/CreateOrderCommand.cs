using MyApp.SharedKernel.Cqrs;

namespace MyApp.Application.Orders.Commands.CreateOrder;

public sealed record CreateOrderItemRequest(Guid ProductId, int Quantity);

public sealed record CreateOrderCommand(
    Guid CustomerId,
    string? Notes,
    IReadOnlyList<CreateOrderItemRequest> Items) : ICommand<CreateOrderResponse>;
