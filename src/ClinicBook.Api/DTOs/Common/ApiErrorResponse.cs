
namespace ClinicBook.Api.DTOs.Common;

public class ApiErrorResponse
{
    public ApiErrorDetail Error { get; set; } = new();

    public static ApiErrorResponse Create(string code, string message)
    {
        return new ApiErrorResponse
        {
            Error = new ApiErrorDetail
            {
                Code = code,
                Message = message
            }
        };
    }
}

public class ApiErrorDetail
{
    public string Code { get; set; } = string.Empty;

    public string Message { get; set; } = string.Empty;

    public string? TraceId { get; set; }
}
