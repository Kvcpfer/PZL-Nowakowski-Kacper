using System.Diagnostics;
using Microsoft.AspNetCore.Diagnostics;

namespace TaskFlow.Api.Errors;

public class RequestLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestLoggingMiddleware> _logger;

    public RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        using var scope = _logger.BeginScope(new Dictionary<string, object>
        {
            ["TraceId"] = context.TraceIdentifier
        });
        context.Response.OnStarting(() =>
        {
            context.Response.Headers["X-Trace-Id"] = context.TraceIdentifier;
            return Task.CompletedTask;
        });
        var start = Stopwatch.GetTimestamp();
        await _next(context);

        var endpoint = context.GetEndpoint()
            ?? context.Features.Get<IExceptionHandlerFeature>()?.Endpoint;
        var route = (endpoint as RouteEndpoint)?.RoutePattern.RawText ?? "(brak trasy)";
        var elapsed = Math.Round(Stopwatch.GetElapsedTime(start).TotalMilliseconds, 2);
        _logger.LogInformation("HTTP {Method} {Route} -> {StatusCode}, kod {ErrorCode}, {ElapsedMs} ms",
            context.Request.Method, route, context.Response.StatusCode,
            context.Items["ErrorCode"], elapsed);
    }
}
