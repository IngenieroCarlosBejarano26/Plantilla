using MyApp.Application.Common.Interfaces;

namespace MyApp.Api.Services;

public sealed class CorrelationIdProvider : ICorrelationIdProvider
{
    private string _correlationId = Guid.NewGuid().ToString();

    public string CorrelationId => _correlationId;

    public void Set(string correlationId) =>
        _correlationId = string.IsNullOrWhiteSpace(correlationId)
            ? Guid.NewGuid().ToString()
            : correlationId;
}
