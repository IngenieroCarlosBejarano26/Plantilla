using MyApp.SharedKernel.Events;

namespace MyApp.Domain.Products.Events;

public sealed record ProductDeletedDomainEvent(Guid ProductId, string Name) : DomainEvent;
