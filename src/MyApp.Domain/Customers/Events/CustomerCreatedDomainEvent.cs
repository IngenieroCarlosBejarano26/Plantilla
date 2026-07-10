using MyApp.SharedKernel.Events;

namespace MyApp.Domain.Customers.Events;

public sealed record CustomerCreatedDomainEvent(Guid CustomerId, string FullName, string Email) : DomainEvent;
