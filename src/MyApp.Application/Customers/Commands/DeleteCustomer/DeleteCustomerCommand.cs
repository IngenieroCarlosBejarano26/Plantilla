using MyApp.SharedKernel.Cqrs;

namespace MyApp.Application.Customers.Commands.DeleteCustomer;

public sealed record DeleteCustomerCommand(Guid Id) : ICommand<DeleteCustomerResponse>;
