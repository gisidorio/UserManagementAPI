using System.Diagnostics;

namespace UserManagementAPI.Middleware;

public sealed class RequestAuditMiddleware(
    RequestDelegate next,
    ILogger<RequestAuditMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        var startedAt = Stopwatch.GetTimestamp();
        var method = context.Request.Method;
        var path = context.Request.Path;
        var traceId = context.TraceIdentifier;

        logger.LogInformation(
            "Received HTTP request {Method} {Path}; trace ID {TraceId}.",
            method,
            path,
            traceId);

        context.Response.OnCompleted(() =>
        {
            logger.LogInformation(
                "Sent HTTP response for {Method} {Path} with status {StatusCode} in {ElapsedMilliseconds} ms; trace ID {TraceId}.",
                method,
                path,
                context.Response.StatusCode,
                Stopwatch.GetElapsedTime(startedAt).TotalMilliseconds,
                traceId);
            return Task.CompletedTask;
        });

        await next(context);
    }
}
