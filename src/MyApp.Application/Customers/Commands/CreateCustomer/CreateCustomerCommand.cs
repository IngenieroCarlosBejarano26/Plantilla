using MyApp.SharedKernel.Cqrs;

namespace MyApp.Application.Customers.Commands.CreateCustomer;

public sealed record CreateCustomerCommand(
    string FirstName,
    string LastName,
    string Email,
    string? Phone) : ICommand<CreateCustomerResponse>;
