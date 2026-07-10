namespace MyApp.Application.Common.Interfaces;

public interface IOutboxWriter
{
    Task WriteAsync(
        string eventType,
        string payload,
        string correlationId,
        CancellationToken cancellationToken = default);
}
