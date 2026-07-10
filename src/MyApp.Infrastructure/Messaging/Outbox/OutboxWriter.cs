using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using MyApp.Application.Common.Interfaces;
using MyApp.Infrastructure.Messaging.Outbox;
using MyApp.Infrastructure.Persistence;
using MyApp.SharedKernel.Constants;

namespace MyApp.Infrastructure.Messaging.Outbox;

public sealed class OutboxWriter(AppDbContext context, IDateTimeProvider dateTimeProvider) : IOutboxWriter
{
    public async Task WriteAsync(
        string eventType,
        string payload,
        string correlationId,
        CancellationToken cancellationToken = default)
    {
        OutboxMessage message = new OutboxMessage
        {
            Id = Guid.NewGuid(),
            EventType = eventType,
            Payload = payload,
            CorrelationId = correlationId,
            Topic = ResolveTopic(eventType),
            Status = OutboxMessageStatus.Pending,
            CreatedAtUtc = dateTimeProvider.UtcNow
        };

        await context.OutboxMessages.AddAsync(message, cancellationToken);
    }

    private static string ResolveTopic(string eventType) =>
        eventType.Contains("Order", StringComparison.OrdinalIgnoreCase) ? KafkaTopics.Orders :
        eventType.Contains("Customer", StringComparison.OrdinalIgnoreCase) ? KafkaTopics.Customers :
        eventType.Contains("Product", StringComparison.OrdinalIgnoreCase) ? KafkaTopics.Products :
        KafkaTopics.Orders;
}

public sealed class OutboxRepository(AppDbContext context)
{
    public async Task<IReadOnlyList<OutboxMessage>> GetPendingAsync(int batchSize, CancellationToken ct) =>
        await context.OutboxMessages
            .Where(x => x.Status == OutboxMessageStatus.Pending)
            .OrderBy(x => x.CreatedAtUtc)
            .Take(batchSize)
            .ToListAsync(ct);

    public async Task MarkPublishedAsync(OutboxMessage message, CancellationToken ct)
    {
        message.Status = OutboxMessageStatus.Published;
        message.ProcessedAtUtc = DateTime.UtcNow;
        await context.SaveChangesAsync(ct);
    }

    public async Task MarkFailedAsync(OutboxMessage message, string error, CancellationToken ct)
    {
        message.Status = OutboxMessageStatus.Failed;
        message.RetryCount++;
        message.Error = error;
        message.ProcessedAtUtc = DateTime.UtcNow;
        await context.SaveChangesAsync(ct);
    }
}
