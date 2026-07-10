using MyApp.Application.Common.Interfaces;

namespace MyApp.WorkerHost.Services;

public sealed class WorkerCorrelationIdProvider : ICorrelationIdProvider
{
    private string _correlationId = Guid.NewGuid().ToString();
    public string CorrelationId => _correlationId;
    public void Set(string correlationId) => _correlationId = correlationId;
}
