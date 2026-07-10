using System.Diagnostics;
using System.Text;

namespace MyApp.Api.Middleware;

public sealed class RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        Stopwatch stopwatch = Stopwatch.StartNew();

        logger.LogInformation(
            "HTTP {Method} {Path} started",
            context.Request.Method,
            context.Request.Path);

        if (logger.IsEnabled(LogLevel.Debug) && HasBody(context.Request))
        {
            context.Request.EnableBuffering();
            string body = await ReadBodyAsync(context.Request).ConfigureAwait(false);
            context.Request.Body.Position = 0;

            if (!string.IsNullOrWhiteSpace(body))
            {
                logger.LogDebug("Request body: {Body}", body);
            }
        }

        await next(context).ConfigureAwait(false);

        stopwatch.Stop();

        logger.LogInformation(
            "HTTP {Method} {Path} responded {StatusCode} in {ElapsedMs}ms",
            context.Request.Method,
            context.Request.Path,
            context.Response.StatusCode,
            stopwatch.ElapsedMilliseconds);
    }

    private static bool HasBody(HttpRequest request) =>
        request.ContentLength > 0 &&
        (HttpMethods.IsPost(request.Method) ||
         HttpMethods.IsPut(request.Method) ||
         HttpMethods.IsPatch(request.Method));

    private static async Task<string> ReadBodyAsync(HttpRequest request)
    {
        using (StreamReader reader = new StreamReader(
            request.Body,
            Encoding.UTF8,
            detectEncodingFromByteOrderMarks: false,
            leaveOpen: true))
        {
            return await reader.ReadToEndAsync().ConfigureAwait(false);
        }
    }
}
