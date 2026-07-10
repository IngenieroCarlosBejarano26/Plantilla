namespace MyApp.Application.Customers.Commands.UpdateCustomer;

public sealed record UpdateCustomerResponse(
    Guid Id,
    string FirstName,
    string LastName,
    string Email,
    string? Phone,
    DateTime? UpdatedAtUtc);
