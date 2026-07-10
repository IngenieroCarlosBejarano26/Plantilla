using MyApp.SharedKernel.Abstractions;

namespace MyApp.Domain.Orders.ValueObjects;

public sealed class OrderNumber : ValueObject
{
    public string Value { get; }

    private OrderNumber(string value) => Value = value;

    public static OrderNumber Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Order number is required.", nameof(value));

        if (value.Length > 50)
            throw new ArgumentException("Order number cannot exceed 50 characters.", nameof(value));

        return new OrderNumber(value.Trim().ToUpperInvariant());
    }

    public static OrderNumber Generate() =>
        Create($"ORD-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..8].ToUpperInvariant()}");

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }

    public override string ToString() => Value;
}
