using MyApp.SharedKernel.Cqrs;

namespace MyApp.Application.Orders.Commands.UpdateOrder;

public sealed record UpdateOrderCommand(Guid Id, string? Notes) : ICommand<UpdateOrderResponse>;
