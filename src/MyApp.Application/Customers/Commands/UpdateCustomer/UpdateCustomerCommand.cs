using MyApp.SharedKernel.Cqrs;

namespace MyApp.Application.Customers.Commands.UpdateCustomer;

public sealed record UpdateCustomerCommand(
    Guid Id,
    string FirstName,
    string LastName,
    string Email,
    string? Phone) : ICommand<UpdateCustomerResponse>;
