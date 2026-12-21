using ClinicBook.Api.DTOs.Common;
using ClinicBook.Api.Services;
using ClinicBook.Api.Storage;
using Microsoft.AspNetCore.Mvc;

namespace ClinicBook.Api.Controllers;

/// <summary>
/// Provides endpoints for discovering doctors and their appointment availability.
/// </summary>
[ApiController]
[Route("api/v1/[controller]")]
[Tags("Doctors")]
public class DoctorsController : ControllerBase
{
    private readonly IDoctorService _doctorService;
    private readonly IAppointmentSlotService _slotService;
    private readonly UploadService _uploadService;

    public DoctorsController(
        IDoctorService doctorService,
        IAppointmentSlotService slotService,
        UploadService uploadService)
    {
        _doctorService = doctorService;
        _slotService = slotService;
        _uploadService = uploadService;
    }

    /// <summary>
    /// Retrieves a paginated list of active doctors.
    /// </summary>
    /// <param name="page">Page number, starting from 1.</param>
    /// <param name="pageSize">Number of doctors per page (1–50).</param>
    /// <param name="specialization">Optional specialty filter.</param>
    /// <response code="200">Returns the requested doctors.</response>
    /// <response code="400">Invalid pagination or unknown query parameter.</response>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public IActionResult GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? specialization = null)
    {
        var allowedParameters = new HashSet<string>(
            ["page", "pageSize", "specialization"],
            StringComparer.OrdinalIgnoreCase);

        var unknownParameter = Request.Query.Keys
            .FirstOrDefault(key => !allowedParameters.Contains(key));

        if (unknownParameter is not null)
            return BadRequest(ApiErrorResponse.Create(
                "UNKNOWN_PARAMETER",
                $"Unknown query parameter: {unknownParameter}."));

        if (page < 1 || pageSize < 1 || pageSize > 50)
            return BadRequest(ApiErrorResponse.Create(
                "VALIDATION_ERROR",
                "Page must be at least 1 and pageSize must be between 1 and 50."));

        var result = _doctorService.GetAll(page, pageSize, specialization);

        return Ok(new
        {
            Page = page,
            PageSize = pageSize,
            TotalCount = result.TotalCount,
            TotalPages = (int)Math.Ceiling(
                result.TotalCount / (double)pageSize),
            Data = result.Doctors
        });
    }

    /// <summary>
    /// Retrieves a doctor by their unique ID.
    /// </summary>
    /// <param name="id">The doctor's ID.</param>
    /// <response code="200">Returns the doctor.</response>
    /// <response code="404">Doctor was not found.</response>
    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult GetById(int id)
    {
        if (Request.Query.Count > 0)
            return BadRequest(ApiErrorResponse.Create(
                "UNKNOWN_PARAMETER", "Unknown query parameters are not allowed."));

        var doctor = _doctorService.GetById(id);

        if (doctor is null)
            return NotFound(ApiErrorResponse.Create(
                "DOCTOR_NOT_FOUND", $"Doctor with ID {id} was not found."));

        return Ok(doctor);
    }

    /// <summary>
    /// Retrieves a doctor's public profile photo.
    /// </summary>
    /// <param name="id">The doctor's ID.</param>
    /// <param name="ct">The request cancellation token.</param>
    /// <response code="200">Returns the profile photo.</response>
    /// <response code="404">Doctor or profile photo was not found.</response>
    [HttpGet("{id:int}/photo")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetPhoto(
        int id,
        CancellationToken ct)
    {
        if (Request.Query.Count > 0)
            return BadRequest(ApiErrorResponse.Create(
                "UNKNOWN_PARAMETER",
                "Unknown query parameters are not allowed."));

        if (_doctorService.GetById(id) is null)
            return NotFound(ApiErrorResponse.Create(
                "DOCTOR_NOT_FOUND",
                $"Doctor with ID {id} was not found."));

        var metadata = _uploadService.GetDoctorPhoto(id);

        if (metadata is null)
            return NotFound(ApiErrorResponse.Create(
                "DOCTOR_PHOTO_NOT_FOUND",
                "This doctor does not have a profile photo."));

        var stream = await _uploadService.OpenAsync(metadata, ct);

        if (stream is null)
            return NotFound(ApiErrorResponse.Create(
                "DOCTOR_PHOTO_NOT_FOUND",
                "The doctor's profile photo could not be found."));

        Response.Headers.CacheControl = "public, max-age=604800";

        return File(stream, metadata.ContentType);
    }

    /// <summary>
    /// Retrieves available appointment slots for a doctor.
    /// </summary>
    /// <param name="id">The doctor's ID.</param>
    /// <response code="200">Returns the doctor's available slots.</response>
    /// <response code="404">Doctor was not found.</response>
    [HttpGet("{id:int}/slots")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult GetAvailableSlots(int id)
    {
        if (Request.Query.Count > 0)
            return BadRequest(ApiErrorResponse.Create(
                "UNKNOWN_PARAMETER", "Unknown query parameters are not allowed."));

        var doctor = _doctorService.GetById(id);

        if (doctor is null)
            return NotFound(ApiErrorResponse.Create(
                "DOCTOR_NOT_FOUND", $"Doctor with ID {id} was not found."));

        var slots = _slotService.GetAvailableSlots(id);

        return Ok(new
        {
            DoctorId = id,
            DoctorName = doctor.FullName,
            TotalAvailableSlots = slots.Count(s => s.IsAvailable),
            Data = slots
        });
    }
}
