namespace MyApp.Application.Common.Interfaces;

public interface IInboxReader
{
    Task<bool> ExistsAsync(string messageId, CancellationToken cancellationToken = default);
}
