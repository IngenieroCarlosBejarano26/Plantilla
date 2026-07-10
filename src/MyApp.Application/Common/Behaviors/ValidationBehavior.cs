using FluentValidation;
using FluentValidation.Results;
using MyApp.SharedKernel.Cqrs;
using MyApp.SharedKernel.Results;
using ValidationError = MyApp.SharedKernel.Results.Error;

namespace MyApp.Application.Common.Behaviors;

public sealed class ValidationBehavior<TRequest, TResponse>(IEnumerable<IValidator<TRequest>> validators)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    public async Task<Result<TResponse>> HandleAsync(
        TRequest request,
        Func<Task<Result<TResponse>>> next,
        CancellationToken cancellationToken = default)
    {
        if (!validators.Any())
        {
            return await next().ConfigureAwait(false);
        }

        ValidationContext<TRequest> context = new ValidationContext<TRequest>(request);
        ValidationResult[] validationResults = await Task.WhenAll(
            validators.Select(validator => validator.ValidateAsync(context, cancellationToken)))
            .ConfigureAwait(false);

        List<ValidationFailure> failures = validationResults
            .SelectMany(result => result.Errors)
            .Where(failure => failure is not null)
            .ToList();

        if (failures.Count == 0)
        {
            return await next().ConfigureAwait(false);
        }

        string errorMessage = string.Join("; ", failures.Select(f => f.ErrorMessage));
        return Result.Failure<TResponse>(ValidationError.Validation("Validation.Error", errorMessage));
    }
}
