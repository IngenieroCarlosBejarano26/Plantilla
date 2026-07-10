using Microsoft.Extensions.Primitives;
using MyApp.Application.Common.Interfaces;
using MyApp.SharedKernel.Constants;

namespace MyApp.Api.Middleware;

public sealed class CorrelationIdMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context, ICorrelationIdProvider correlationIdProvider)
    {
        string correlationId = context.Request.Headers.TryGetValue(
            CorrelationIdConstants.HeaderName,
            out StringValues headerValue) && !string.IsNullOrWhiteSpace(headerValue)
            ? headerValue.ToString()
            : Guid.NewGuid().ToString();

        correlationIdProvider.Set(correlationId);
        context.Items[CorrelationIdConstants.ItemKey] = correlationId;
        context.Response.Headers[CorrelationIdConstants.HeaderName] = correlationId;

        using (Serilog.Context.LogContext.PushProperty("CorrelationId", correlationId))
        {
            await next(context).ConfigureAwait(false);
        }
    }
}
