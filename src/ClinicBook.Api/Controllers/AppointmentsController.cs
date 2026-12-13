using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using ClinicBook.Api.Common;
using ClinicBook.Api.DTOs.Appointments;
using ClinicBook.Api.DTOs.Common;
using ClinicBook.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace ClinicBook.Api.Controllers;

/// <summary>
/// Provides endpoints for creating, retrieving, updating, and cancelling appointments.
/// </summary>
[ApiController]
[Route("api/v1/[controller]")]
[Tags("Appointments")]
public class AppointmentsController : ControllerBase
{
    private readonly IAppointmentService _appointmentService;

    public AppointmentsController(IAppointmentService appointmentService)
    {
        _appointmentService = appointmentService;
    }

    /// <summary>
    /// Books an available appointment slot.
    /// </summary>
    /// <remarks>
    /// Example request:
    ///
    ///     {
    ///       "doctorId": 1,
    ///       "patientId": 1,
    ///       "slotId": 1
    ///     }
    ///
    /// </remarks>
    /// <response code="201">Appointment created successfully.</response>
    /// <response code="400">Invalid request data.</response>
    /// <response code="404">Doctor or appointment slot was not found.</response>
    /// <response code="409">The appointment slot is already booked.</response>
    [HttpPost]
    [Authorize(Roles = "Patient")]
    [ProducesResponseType(typeof(AppointmentResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status409Conflict)]
    public IActionResult Create(CreateAppointmentRequestDto request)
    {
        if (Request.Query.Count > 0)
            return BadRequest(ApiErrorResponse.Create(
                "UNKNOWN_PARAMETER", "Unknown query parameters are not allowed."));

        request.PatientId = GetCurrentUserId();

        var result = _appointmentService.Create(request);

        if (!result.IsSuccess)
        {
            var error = ApiErrorResponse.Create(
                result.ErrorCode ?? "BOOKING_FAILED",
                result.ErrorMessage ?? "The appointment could not be created.");

            return result.ErrorCode switch
            {
                "SLOT_TAKEN" => Conflict(error),
                "DOCTOR_NOT_FOUND" or "SLOT_NOT_FOUND" => NotFound(error),
                _ => BadRequest(error)
            };
        }

        var appointment = result.Value!;

        return CreatedAtAction(
            nameof(GetById),
            new { id = appointment.Id },
            appointment);
    }

    /// <summary>
    /// Retrieves an appointment by its unique ID.
    /// </summary>
    /// <param name="id">The appointment ID.</param>
    /// <response code="200">Appointment found.</response>
    /// <response code="404">Appointment was not found.</response>
    [HttpGet("{id:int}")]
    [Authorize(Roles = "Patient,Doctor,Admin")]
    [ProducesResponseType(typeof(AppointmentResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public IActionResult GetById(int id)
    {
        if (Request.Query.Count > 0)
            return BadRequest(ApiErrorResponse.Create(
                "UNKNOWN_PARAMETER", "Unknown query parameters are not allowed."));

        var appointment = _appointmentService.GetById(id);

        if (appointment is null)
            return NotFound(ApiErrorResponse.Create(
                "APPOINTMENT_NOT_FOUND", $"Appointment {id} was not found."));

        if (User.IsInRole("Patient") && appointment.PatientId != GetCurrentUserId())
            return Forbid();

        return Ok(appointment);
    }

    /// <summary>
    /// Retrieves all appointments belonging to a patient.
    /// </summary>
    /// <param name="patientId">The patient's ID.</param>
    /// <response code="200">Returns the patient's appointments.</response>
    /// <response code="400">Invalid patient ID.</response>
    [HttpGet("patient/{patientId:int}")]
    [Authorize(Roles = "Patient")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    public IActionResult GetByPatient(int patientId)
    {
        if (Request.Query.Count > 0)
            return BadRequest(ApiErrorResponse.Create(
                "UNKNOWN_PARAMETER", "Unknown query parameters are not allowed."));

        if (patientId < 1)
            return BadRequest(ApiErrorResponse.Create(
                "VALIDATION_ERROR", "Patient ID must be greater than zero."));

        if (patientId != GetCurrentUserId())
            return Forbid();

        var appointments = _appointmentService.GetByPatient(patientId);

        return Ok(new
        {
            PatientId = patientId,
            TotalCount = appointments.Count,
            Data = appointments
        });
    }

    /// <summary>
    /// Updates an appointment's status.
    /// </summary>
    /// <param name="id">The appointment ID.</param>
    /// <param name="request">The new appointment status.</param>
    /// <response code="204">Status updated successfully.</response>
    /// <response code="400">Invalid status.</response>
    /// <response code="404">Appointment was not found.</response>
    [HttpPatch("{id:int}/status")]
    [Authorize(Roles = "Doctor,Admin")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public IActionResult UpdateStatus(
        int id,
        UpdateAppointmentStatusRequestDto request)
    {
        if (Request.Query.Count > 0)
            return BadRequest(ApiErrorResponse.Create(
                "UNKNOWN_PARAMETER", "Unknown query parameters are not allowed."));

        try
        {
            var updated = _appointmentService.UpdateStatus(id, request.Status);

            if (!updated)
                return NotFound(ApiErrorResponse.Create(
                    "APPOINTMENT_NOT_FOUND", $"Appointment {id} was not found."));

            return NoContent();
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ApiErrorResponse.Create("VALIDATION_ERROR", ex.Message));
        }
    }

    /// <summary>
    /// Cancels an appointment when the cancellation policy allows it.
    /// </summary>
    /// <param name="id">The appointment ID.</param>
    /// <response code="204">Appointment cancelled successfully.</response>
    /// <response code="404">Appointment was not found.</response>
    /// <response code="409">Cancellation is not allowed.</response>
    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Patient,Admin")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status409Conflict)]
    public IActionResult Cancel(int id)
    {
        if (Request.Query.Count > 0)
            return BadRequest(ApiErrorResponse.Create(
                "UNKNOWN_PARAMETER", "Unknown query parameters are not allowed."));

        var existing = _appointmentService.GetById(id);

        if (existing is null)
            return NotFound(ApiErrorResponse.Create(
                "APPOINTMENT_NOT_FOUND", $"Appointment {id} was not found."));

        if (User.IsInRole("Patient") && existing.PatientId != GetCurrentUserId())
            return Forbid();
        try
        {
            var cancelled = _appointmentService.Cancel(id);

            if (!cancelled)
                return NotFound(ApiErrorResponse.Create(
                    "APPOINTMENT_NOT_FOUND", $"Appointment {id} was not found."));

            return NoContent();
        }
        catch (CancellationWindowClosedException ex)
        {
            return Conflict(ApiErrorResponse.Create(
                "CANCELLATION_WINDOW_CLOSED", ex.Message));
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ApiErrorResponse.Create(
                "APPOINTMENT_CANNOT_BE_CANCELLED", ex.Message));
        }
    }

    private int GetCurrentUserId()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue("sub");

        return int.TryParse(userId, out var id) ? id : 0;
    }
}

