using FluentValidation;

namespace MyApp.Application.Customers.Commands.DeleteCustomer;

public sealed class DeleteCustomerValidator : AbstractValidator<DeleteCustomerCommand>
{
    public DeleteCustomerValidator() => RuleFor(x => x.Id).NotEmpty();
}
