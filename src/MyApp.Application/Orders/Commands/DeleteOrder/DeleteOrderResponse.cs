namespace MyApp.Application.Orders.Commands.DeleteOrder;

public sealed record DeleteOrderResponse(Guid Id, string OrderNumber);
