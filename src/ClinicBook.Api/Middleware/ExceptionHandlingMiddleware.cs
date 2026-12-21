using ClinicBook.Api.DTOs.Common;
using Microsoft.AspNetCore.Server.Kestrel.Core;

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

            if (context.Response.HasStarted)
                throw;

            context.Response.Clear();

            var isPayloadTooLarge =
                exception is Microsoft.AspNetCore.Http.BadHttpRequestException badRequest &&
                badRequest.StatusCode == StatusCodes.Status413PayloadTooLarge;

            if (isPayloadTooLarge)
            {
                _logger.LogWarning(
                    "Request body exceeded the allowed size. TraceId: {TraceId}",
                    traceId);

                context.Response.StatusCode =
                    StatusCodes.Status413PayloadTooLarge;

                var response = ApiErrorResponse.Create(
                    "PAYLOAD_TOO_LARGE",
                    "The request body exceeds the maximum allowed size of 1 MB.");

                response.Error.TraceId = traceId;

                await context.Response.WriteAsJsonAsync(response);
                return;
            }

            _logger.LogError(
                "Unhandled exception. Type: {ExceptionType}. TraceId: {TraceId}",
                exception.GetType().Name,
                traceId);

            context.Response.StatusCode =
                StatusCodes.Status500InternalServerError;

            var errorResponse = ApiErrorResponse.Create(
                "INTERNAL_SERVER_ERROR",
                "An unexpected error occurred.");

            errorResponse.Error.TraceId = traceId;

            await context.Response.WriteAsJsonAsync(errorResponse);
        }
    }
}