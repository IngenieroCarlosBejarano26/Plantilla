namespace MyApp.Application.Orders.Commands.CreateOrder;

public sealed record CreateOrderResponse(
    Guid Id,
    string OrderNumber,
    Guid CustomerId,
    string Status,
    decimal TotalAmount,
    DateTime CreatedAtUtc);
