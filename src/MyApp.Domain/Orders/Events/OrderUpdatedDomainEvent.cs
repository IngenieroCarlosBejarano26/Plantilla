using MyApp.SharedKernel.Events;

namespace MyApp.Domain.Orders.Events;

public sealed record OrderUpdatedDomainEvent(
    Guid OrderId,
    string OrderNumber,
    string Status) : DomainEvent;
