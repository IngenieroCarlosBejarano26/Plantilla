using MyApp.Domain.Orders.ValueObjects;
using MyApp.SharedKernel.Abstractions;

namespace MyApp.Domain.Orders;

public sealed class OrderItem : Entity<Guid>
{
    public Guid OrderId { get; private set; }
    public Guid ProductId { get; private set; }
    public string ProductName { get; private set; } = string.Empty;
    public int Quantity { get; private set; }
    public Money UnitPrice { get; private set; } = Money.Create(0);

    private OrderItem() { }

    internal static OrderItem Create(
        Guid productId,
        string productName,
        int quantity,
        Money unitPrice)
    {
        if (quantity <= 0)
            throw new ArgumentException("Quantity must be greater than zero.", nameof(quantity));

        return new OrderItem
        {
            Id = Guid.NewGuid(),
            ProductId = productId,
            ProductName = productName,
            Quantity = quantity,
            UnitPrice = unitPrice
        };
    }

    public Money LineTotal() => Money.Create(UnitPrice.Amount * Quantity, UnitPrice.Currency);
}
