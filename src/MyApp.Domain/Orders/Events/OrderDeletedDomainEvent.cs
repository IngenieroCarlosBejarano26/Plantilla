using MyApp.SharedKernel.Events;

namespace MyApp.Domain.Orders.Events;

public sealed record OrderDeletedDomainEvent(Guid OrderId, string OrderNumber) : DomainEvent;
