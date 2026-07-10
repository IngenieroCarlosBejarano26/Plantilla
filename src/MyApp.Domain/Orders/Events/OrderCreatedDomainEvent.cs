using MyApp.SharedKernel.Events;

namespace MyApp.Domain.Orders.Events;

public sealed record OrderCreatedDomainEvent(
    Guid OrderId,
    string OrderNumber,
    Guid CustomerId,
    decimal TotalAmount) : DomainEvent;
