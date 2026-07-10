using Microsoft.EntityFrameworkCore;
using MyApp.Application.Common.Interfaces;
using MyApp.Infrastructure.Messaging.Inbox;
using MyApp.Infrastructure.Persistence;

namespace MyApp.Infrastructure.Messaging.Inbox;

public sealed class InboxWriter(AppDbContext context, IDateTimeProvider dateTimeProvider)
{
    public async Task WriteAsync(
        string messageId,
        string eventType,
        string payload,
        string correlationId,
        CancellationToken cancellationToken = default)
    {
        if (await context.InboxMessages.AnyAsync(x => x.MessageId == messageId, cancellationToken))
            return;

        InboxMessage message = new InboxMessage
        {
            Id = Guid.NewGuid(),
            MessageId = messageId,
            EventType = eventType,
            Payload = payload,
            CorrelationId = correlationId,
            Status = InboxMessageStatus.Received,
            ReceivedAtUtc = dateTimeProvider.UtcNow
        };

        await context.InboxMessages.AddAsync(message, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
    }
}

public sealed class InboxReader(AppDbContext context) : IInboxReader
{
    public async Task<bool> ExistsAsync(string messageId, CancellationToken cancellationToken = default) =>
        await context.InboxMessages.AnyAsync(x => x.MessageId == messageId, cancellationToken);
}

public sealed class InboxRepository(AppDbContext context)
{
    public async Task<IReadOnlyList<InboxMessage>> GetReceivedAsync(int batchSize, CancellationToken ct) =>
        await context.InboxMessages
            .Where(x => x.Status == InboxMessageStatus.Received)
            .OrderBy(x => x.ReceivedAtUtc)
            .Take(batchSize)
            .ToListAsync(ct);

    public async Task MarkProcessedAsync(InboxMessage message, CancellationToken ct)
    {
        message.Status = InboxMessageStatus.Processed;
        message.ProcessedAtUtc = DateTime.UtcNow;
        await context.SaveChangesAsync(ct);
    }

    public async Task MarkFailedAsync(InboxMessage message, string error, CancellationToken ct)
    {
        message.Status = InboxMessageStatus.Failed;
        message.RetryCount++;
        message.Error = error;
        await context.SaveChangesAsync(ct);
    }
}
