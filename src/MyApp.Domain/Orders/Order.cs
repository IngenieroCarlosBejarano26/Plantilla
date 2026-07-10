using MyApp.Domain.Orders.Events;
using MyApp.Domain.Orders.ValueObjects;
using MyApp.SharedKernel.Abstractions;
using MyApp.SharedKernel.Exceptions;

namespace MyApp.Domain.Orders;

public sealed class Order : AggregateRoot<Guid>, IAuditableEntity
{
    private readonly List<OrderItem> _items = [];

    public OrderNumber OrderNumber { get; private set; } = OrderNumber.Create("TEMP");
    public Guid CustomerId { get; private set; }
    public OrderStatus Status { get; private set; } = OrderStatus.Pending;
    public Money TotalAmount { get; private set; } = Money.Create(0);
    public string? Notes { get; private set; }
    public IReadOnlyCollection<OrderItem> Items => _items.AsReadOnly();
    public DateTime CreatedAtUtc { get; private set; }
    public string? CreatedBy { get; private set; }
    public DateTime? UpdatedAtUtc { get; private set; }
    public string? UpdatedBy { get; private set; }

    private Order() { }

    public static Order Create(Guid customerId, string? notes, string? createdBy)
    {
        Order order = new Order
        {
            Id = Guid.NewGuid(),
            OrderNumber = OrderNumber.Generate(),
            CustomerId = customerId,
            Notes = notes,
            Status = OrderStatus.Pending,
            TotalAmount = Money.Create(0),
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = createdBy
        };

        order.RaiseDomainEvent(new OrderCreatedDomainEvent(
            order.Id, order.OrderNumber.Value, order.CustomerId, 0));

        return order;
    }

    public void AddItem(Guid productId, string productName, int quantity, Money unitPrice)
    {
        if (Status == OrderStatus.Cancelled)
            throw new ConflictException("Cannot add items to a cancelled order.");

        _items.Add(OrderItem.Create(productId, productName, quantity, unitPrice));
        RecalculateTotal();
    }

    public void UpdateDetails(string? notes, string? updatedBy)
    {
        Notes = notes;
        UpdatedAtUtc = DateTime.UtcNow;
        UpdatedBy = updatedBy;
        RaiseDomainEvent(new OrderUpdatedDomainEvent(Id, OrderNumber.Value, Status.Name));
    }

    public void Confirm(string? updatedBy)
    {
        if (Status != OrderStatus.Pending)
            throw new ConflictException("Only pending orders can be confirmed.");

        if (_items.Count == 0)
            throw new ConflictException("Cannot confirm an order without items.");

        Status = OrderStatus.Confirmed;
        UpdatedAtUtc = DateTime.UtcNow;
        UpdatedBy = updatedBy;
        RaiseDomainEvent(new OrderUpdatedDomainEvent(Id, OrderNumber.Value, Status.Name));
    }

    public void Cancel(string? updatedBy)
    {
        if (Status == OrderStatus.Delivered)
            throw new ConflictException("Cannot cancel a delivered order.");

        Status = OrderStatus.Cancelled;
        UpdatedAtUtc = DateTime.UtcNow;
        UpdatedBy = updatedBy;
        RaiseDomainEvent(new OrderUpdatedDomainEvent(Id, OrderNumber.Value, Status.Name));
    }

    public void MarkDeleted()
    {
        RaiseDomainEvent(new OrderDeletedDomainEvent(Id, OrderNumber.Value));
    }

    private void RecalculateTotal()
    {
        Money total = _items.Aggregate(Money.Create(0), (acc, item) => acc.Add(item.LineTotal()));
        TotalAmount = total;
    }
}
