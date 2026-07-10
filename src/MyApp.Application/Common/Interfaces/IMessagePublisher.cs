namespace MyApp.Application.Common.Interfaces;

public interface IMessagePublisher
{
    Task PublishAsync(
        string topic,
        string messageType,
        string payload,
        string correlationId,
        CancellationToken cancellationToken = default);
}
