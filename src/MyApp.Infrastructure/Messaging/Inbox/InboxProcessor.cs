using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using MyApp.Infrastructure.Messaging.Inbox;

namespace MyApp.Infrastructure.Messaging.Inbox;

public sealed class InboxProcessor(
    IServiceScopeFactory scopeFactory,
    ILogger<InboxProcessor> logger)
{
    public async Task ProcessBatchAsync(int batchSize, CancellationToken cancellationToken)
    {
        using IServiceScope scope = scopeFactory.CreateScope();
        InboxRepository repository = scope.ServiceProvider.GetRequiredService<InboxRepository>();

        IReadOnlyList<InboxMessage> messages = await repository.GetReceivedAsync(batchSize, cancellationToken);

        foreach (InboxMessage message in messages)
        {
            try
            {
                logger.LogInformation(
                    "Processing inbox message {MessageId} of type {EventType}",
                    message.MessageId, message.EventType);

                // Extension point: dispatch to internal handlers by EventType
                await repository.MarkProcessedAsync(message, cancellationToken);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to process inbox message {MessageId}", message.MessageId);
                await repository.MarkFailedAsync(message, ex.Message, cancellationToken);
            }
        }
    }
}
