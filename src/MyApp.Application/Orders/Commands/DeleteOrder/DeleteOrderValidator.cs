using FluentValidation;

namespace MyApp.Application.Orders.Commands.DeleteOrder;

public sealed class DeleteOrderValidator : AbstractValidator<DeleteOrderCommand>
{
    public DeleteOrderValidator() => RuleFor(x => x.Id).NotEmpty();
}
