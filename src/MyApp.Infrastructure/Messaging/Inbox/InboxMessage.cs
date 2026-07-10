namespace MyApp.Infrastructure.Messaging.Inbox;

public enum InboxMessageStatus
{
    Received = 1,
    Processing = 2,
    Processed = 3,
    Failed = 4
}

public sealed class InboxMessage
{
    public Guid Id { get; set; }
    public string MessageId { get; set; } = string.Empty;
    public string EventType { get; set; } = string.Empty;
    public string Payload { get; set; } = string.Empty;
    public string CorrelationId { get; set; } = string.Empty;
    public InboxMessageStatus Status { get; set; } = InboxMessageStatus.Received;
    public int RetryCount { get; set; }
    public string? Error { get; set; }
    public DateTime ReceivedAtUtc { get; set; }
    public DateTime? ProcessedAtUtc { get; set; }
}
