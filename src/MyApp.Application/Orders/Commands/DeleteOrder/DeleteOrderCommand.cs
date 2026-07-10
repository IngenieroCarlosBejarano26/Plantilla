using MyApp.SharedKernel.Cqrs;

namespace MyApp.Application.Orders.Commands.DeleteOrder;

public sealed record DeleteOrderCommand(Guid Id) : ICommand<DeleteOrderResponse>;
