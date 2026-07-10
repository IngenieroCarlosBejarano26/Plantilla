using MyApp.SharedKernel.Events;

namespace MyApp.Domain.Customers.Events;

public sealed record CustomerUpdatedDomainEvent(Guid CustomerId, string FullName) : DomainEvent;
