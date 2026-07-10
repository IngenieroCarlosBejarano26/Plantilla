using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using MyApp.Application.Common.Interfaces;
using MyApp.Infrastructure.Messaging.Kafka;
using MyApp.Infrastructure.Messaging.Outbox;

namespace MyApp.Infrastructure.Messaging.Outbox;

public sealed class OutboxProcessor(
    IServiceScopeFactory scopeFactory,
    ILogger<OutboxProcessor> logger)
{
    public async Task ProcessBatchAsync(int batchSize, CancellationToken cancellationToken)
    {
        using IServiceScope scope = scopeFactory.CreateScope();
        OutboxRepository repository = scope.ServiceProvider.GetRequiredService<OutboxRepository>();
        IMessagePublisher publisher = scope.ServiceProvider.GetRequiredService<IMessagePublisher>();

        IReadOnlyList<OutboxMessage> messages = await repository.GetPendingAsync(batchSize, cancellationToken);

        foreach (OutboxMessage message in messages)
        {
            try
            {
                await publisher.PublishAsync(
                    message.Topic,
                    message.EventType,
                    message.Payload,
                    message.CorrelationId,
                    cancellationToken);

                await repository.MarkPublishedAsync(message, cancellationToken);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to publish outbox message {MessageId}", message.Id);
                await repository.MarkFailedAsync(message, ex.Message, cancellationToken);
            }
        }
    }
}
