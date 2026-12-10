using ClinicBook.Api.DTOs.Common;

namespace ClinicBook.Api.Middleware;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(
        RequestDelegate next,
        ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception exception)
        {
            var traceId = context.TraceIdentifier;

            _logger.LogError(
                "Unhandled exception. Type: {ExceptionType}. TraceId: {TraceId}",
                exception.GetType().Name,
                traceId);

            if (context.Response.HasStarted)
                throw;

            context.Response.Clear();
            context.Response.StatusCode =
                StatusCodes.Status500InternalServerError;

            var response = ApiErrorResponse.Create(
                "INTERNAL_SERVER_ERROR",
                "An unexpected error occurred.");

            response.Error.TraceId = traceId;

            await context.Response.WriteAsJsonAsync(response);
        }
    }
}
