using FluentAssertions;
using MyApp.SharedKernel.Results;

namespace MyApp.UnitTests.SharedKernel;

public sealed class ResultTests
{
    [Fact]
    public void Success_ShouldCreateSuccessfulResult()
    {
        Result result = Result.Success();

        result.IsSuccess.Should().BeTrue();
        result.IsFailure.Should().BeFalse();
    }

    [Fact]
    public void Success_Generic_ShouldContainValue()
    {
        Result<int> result = Result.Success(42);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(42);
    }

    [Fact]
    public void Failure_ShouldContainError()
    {
        Error error = Error.NotFound("Order", Guid.NewGuid());
        Result result = Result.Failure(error);

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(error);
    }

    [Fact]
    public void Failure_Generic_ShouldThrowWhenAccessingValue()
    {
        Result<int> result = Result.Failure<int>(Error.Validation("Test", "Invalid"));

        result.IsFailure.Should().BeTrue();
        Func<int> action = () => _ = result.Value;
        action.Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public void Match_ShouldInvokeCorrectDelegate()
    {
        Result<int> result = Result.Success(10);

        int value = result.Match(
            onSuccess: v => v * 2,
            onFailure: _ => 0);

        value.Should().Be(20);
    }
}
