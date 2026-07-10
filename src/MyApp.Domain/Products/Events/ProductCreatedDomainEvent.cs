using MyApp.Domain.Orders.ValueObjects;
using MyApp.SharedKernel.Events;

namespace MyApp.Domain.Products.Events;

public sealed record ProductCreatedDomainEvent(Guid ProductId, string Name, decimal Price) : DomainEvent;
