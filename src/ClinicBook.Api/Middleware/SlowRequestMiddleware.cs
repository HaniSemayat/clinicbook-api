using System.Diagnostics;

namespace ClinicBook.Api.Middleware;

public class SlowRequestMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<SlowRequestMiddleware> _logger;
    private const int SlowRequestThresholdMs = 1000;

    public SlowRequestMiddleware(
        RequestDelegate next,
        ILogger<SlowRequestMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var stopwatch = Stopwatch.StartNew();

        try
        {
            await _next(context);
        }
        finally
        {
            stopwatch.Stop();

            if (stopwatch.ElapsedMilliseconds >= SlowRequestThresholdMs)
            {
                _logger.LogWarning(
                    "Slow request detected. Method: {Method}, Path: {Path}, Duration: {DurationMs}ms, RequestId: {RequestId}",
                    context.Request.Method,
                    context.Request.Path,
                    stopwatch.ElapsedMilliseconds,
                    context.TraceIdentifier);
            }
        }
    }
}
