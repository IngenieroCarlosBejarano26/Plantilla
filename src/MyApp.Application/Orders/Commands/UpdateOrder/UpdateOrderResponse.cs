namespace MyApp.Application.Orders.Commands.UpdateOrder;

public sealed record UpdateOrderResponse(
    Guid Id,
    string OrderNumber,
    string Status,
    string? Notes,
    DateTime? UpdatedAtUtc);
