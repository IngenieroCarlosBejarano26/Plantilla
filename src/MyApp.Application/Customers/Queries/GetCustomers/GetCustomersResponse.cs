namespace MyApp.Application.Customers.Queries.GetCustomers;

public sealed record CustomerListItemResponse(
    Guid Id,
    string FirstName,
    string LastName,
    string Email,
    string? Phone,
    bool IsActive,
    DateTime CreatedAtUtc);

public sealed record GetCustomersResponse(
    IReadOnlyList<CustomerListItemResponse> Items,
    int Page,
    int PageSize,
    int TotalCount,
    int TotalPages);
