using System.Text.Json;
using MyApp.Application.Common.Interfaces;
using MyApp.SharedKernel.Abstractions;

namespace MyApp.Application.Common.Services;

public interface IDomainEventPublisher
{
    Task PublishAsync(IEnumerable<IDomainEvent> domainEvents, CancellationToken cancellationToken = default);
}

public sealed class DomainEventPublisher(
    IOutboxWriter outboxWriter,
    ICorrelationIdProvider correlationIdProvider) : IDomainEventPublisher
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public async Task PublishAsync(IEnumerable<IDomainEvent> domainEvents, CancellationToken cancellationToken = default)
    {
        foreach (IDomainEvent domainEvent in domainEvents)
        {
            string eventType = domainEvent.GetType().Name;
            string payload = JsonSerializer.Serialize(domainEvent, domainEvent.GetType(), JsonOptions);

            await outboxWriter.WriteAsync(
                eventType,
                payload,
                correlationIdProvider.CorrelationId,
                cancellationToken);
        }
    }
}
