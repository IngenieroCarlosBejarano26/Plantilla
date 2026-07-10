using MyApp.SharedKernel.Events;

namespace MyApp.Domain.Products.Events;

public sealed record ProductUpdatedDomainEvent(Guid ProductId, string Name) : DomainEvent;
