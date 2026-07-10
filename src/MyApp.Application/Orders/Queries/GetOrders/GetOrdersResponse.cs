namespace MyApp.Application.Orders.Queries.GetOrders;

public sealed record OrderListItemResponse(
    Guid Id,
    string OrderNumber,
    Guid CustomerId,
    string Status,
    decimal TotalAmount,
    DateTime CreatedAtUtc);

public sealed record GetOrdersResponse(
    IReadOnlyList<OrderListItemResponse> Items,
    int Page,
    int PageSize,
    int TotalCount,
    int TotalPages);
