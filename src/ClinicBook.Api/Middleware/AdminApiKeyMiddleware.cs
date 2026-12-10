using System.Security.Cryptography;
using System.Text;
using ClinicBook.Api.DTOs.Common;

namespace ClinicBook.Api.Middleware;

public class AdminApiKeyMiddleware
{
    private readonly RequestDelegate _next;
    private readonly IConfiguration _configuration;
    private readonly ILogger<AdminApiKeyMiddleware> _logger;

    public AdminApiKeyMiddleware(
        RequestDelegate next,
        IConfiguration configuration,
        ILogger<AdminApiKeyMiddleware> logger)
    {
        _next = next;
        _configuration = configuration;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        if (!context.Request.Path.StartsWithSegments(
            "/api/v1/admin",
            StringComparison.OrdinalIgnoreCase))
        {
            await _next(context);
            return;
        }

        var expectedKey = _configuration["ClinicBook:AdminApiKey"];

        if (string.IsNullOrWhiteSpace(expectedKey))
        {
            _logger.LogCritical("Admin API key is not configured.");

            context.Response.StatusCode =
                StatusCodes.Status500InternalServerError;

            await context.Response.WriteAsJsonAsync(
                ApiErrorResponse.Create(
                    "ADMIN_KEY_NOT_CONFIGURED",
                    "Admin access is not configured."));

            return;
        }

        var suppliedKey = context.Request.Headers["X-Admin-Key"].ToString();

        var expectedBytes = Encoding.UTF8.GetBytes(expectedKey);
        var suppliedBytes = Encoding.UTF8.GetBytes(suppliedKey);

        var isValid = suppliedBytes.Length == expectedBytes.Length &&
            CryptographicOperations.FixedTimeEquals(
                suppliedBytes,
                expectedBytes);

        if (!isValid)
        {
            context.Response.StatusCode =
                StatusCodes.Status401Unauthorized;

            await context.Response.WriteAsJsonAsync(
                ApiErrorResponse.Create(
                    "INVALID_ADMIN_KEY",
                    "A valid admin API key is required."));

            return;
        }

        await _next(context);
    }
}
