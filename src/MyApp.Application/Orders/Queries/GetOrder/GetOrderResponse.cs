namespace MyApp.Application.Orders.Queries.GetOrder;

public sealed record GetOrderItemResponse(
    Guid ProductId,
    string ProductName,
    int Quantity,
    decimal UnitPrice,
    decimal LineTotal);

public sealed record GetOrderResponse(
    Guid Id,
    string OrderNumber,
    Guid CustomerId,
    string Status,
    decimal TotalAmount,
    string? Notes,
    IReadOnlyList<GetOrderItemResponse> Items,
    DateTime CreatedAtUtc);
