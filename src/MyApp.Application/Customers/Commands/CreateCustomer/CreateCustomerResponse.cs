namespace MyApp.Application.Customers.Commands.CreateCustomer;

public sealed record CreateCustomerResponse(
    Guid Id,
    string FirstName,
    string LastName,
    string Email,
    string? Phone,
    DateTime CreatedAtUtc);
