using MyApp.SharedKernel.Events;

namespace MyApp.Domain.Customers.Events;

public sealed record CustomerDeletedDomainEvent(Guid CustomerId, string Email) : DomainEvent;
