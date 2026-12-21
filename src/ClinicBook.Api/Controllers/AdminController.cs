using ClinicBook.Api.DTOs.Common;
using ClinicBook.Api.Services;
using ClinicBook.Api.Storage;
using Microsoft.AspNetCore.Mvc;

namespace ClinicBook.Api.Controllers;

/// <summary>
/// Provides administrative endpoints for ClinicBook.
/// These endpoints are protected by the Admin API key middleware.
/// </summary>
[ApiController]
[Route("api/v1/admin")]
[Tags("Administration")]
public class AdminController : ControllerBase
{
    private readonly IDoctorService _doctorService;
    private readonly UploadService _uploadService;

    public AdminController(
        IDoctorService doctorService,
        UploadService uploadService)
    {
        _doctorService = doctorService;
        _uploadService = uploadService;
    }

    /// <summary>
    /// Checks whether administrative access is authorized.
    /// </summary>
    [HttpGet("status")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public IActionResult GetStatus()
    {
        return Ok(new
        {
            Status = "Authorized",
            Message = "Admin access granted.",
            Service = "ClinicBook"
        });
    }

    /// <summary>
    /// Uploads or replaces a doctor's public profile photo.
    /// </summary>
    /// <param name="id">The doctor's ID.</param>
    /// <param name="file">The image file.</param>
/// <param name="ct">The request cancellation token.</param>
    [HttpPost("doctors/{id:int}/photo")]
    [Consumes("multipart/form-data")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status413PayloadTooLarge)]
    public async Task<IActionResult> UploadDoctorPhoto(
        int id,
        [FromForm] IFormFile? file,
        CancellationToken ct)
    {
        if (id <= 0)
        {
            return BadRequest(ApiErrorResponse.Create(
                "INVALID_DOCTOR_ID",
                "A valid doctor ID is required."));
        }

        if (_doctorService.GetById(id) is null)
        {
            return NotFound(ApiErrorResponse.Create(
                "DOCTOR_NOT_FOUND",
                "The requested doctor was not found."));
        }

        if (file is null)
        {
            return BadRequest(ApiErrorResponse.Create(
                "FILE_REQUIRED",
                "Please provide an image file using the 'file' form field."));
        }

        var result = await _uploadService.SaveDoctorPhotoAsync(
            id,
            file,
            ct);

        if (!result.IsValid)
        {
            var response = ApiErrorResponse.Create(
                result.ErrorCode!,
                result.ErrorMessage!);

            response.Error.TraceId = HttpContext.TraceIdentifier;

            if (result.ErrorCode == "FILE_TOO_LARGE")
                return StatusCode(
                    StatusCodes.Status413PayloadTooLarge,
                    response);

            return BadRequest(response);
        }

        return Ok(new
        {
            Message = "Doctor profile photo uploaded successfully.",
            DoctorId = id,
            OriginalFileName = Path.GetFileName(file.FileName),
            ContentType = result.ContentType,
            MaxFileSizeBytes = UploadFileValidator.MaxFileSize
        });
    }
}

