using ClinicBook.Api.Common;
using ClinicBook.Api.DTOs.Appointments;
using ClinicBook.Api.DTOs.Common;
using ClinicBook.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace ClinicBook.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class AppointmentsController : ControllerBase
{
    private readonly IAppointmentService _appointmentService;

    public AppointmentsController(IAppointmentService appointmentService)
    {
        _appointmentService = appointmentService;
    }

    [HttpPost]
    public IActionResult Create(CreateAppointmentRequestDto request)
    {
        if (Request.Query.Count > 0)
            return BadRequest(ApiErrorResponse.Create(
                "UNKNOWN_PARAMETER", "Unknown query parameters are not allowed."));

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

    [HttpGet("{id:int}")]
    public IActionResult GetById(int id)
    {
        if (Request.Query.Count > 0)
            return BadRequest(ApiErrorResponse.Create(
                "UNKNOWN_PARAMETER", "Unknown query parameters are not allowed."));

        var appointment = _appointmentService.GetById(id);

        if (appointment is null)
            return NotFound(ApiErrorResponse.Create(
                "APPOINTMENT_NOT_FOUND", $"Appointment {id} was not found."));

        return Ok(appointment);
    }

    [HttpGet("patient/{patientId:int}")]
    public IActionResult GetByPatient(int patientId)
    {
        if (Request.Query.Count > 0)
            return BadRequest(ApiErrorResponse.Create(
                "UNKNOWN_PARAMETER", "Unknown query parameters are not allowed."));

        if (patientId < 1)
            return BadRequest(ApiErrorResponse.Create(
                "VALIDATION_ERROR", "Patient ID must be greater than zero."));

        var appointments = _appointmentService.GetByPatient(patientId);

        return Ok(new
        {
            PatientId = patientId,
            TotalCount = appointments.Count,
            Data = appointments
        });
    }

    [HttpPatch("{id:int}/status")]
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

    [HttpDelete("{id:int}")]
    public IActionResult Cancel(int id)
    {
        if (Request.Query.Count > 0)
            return BadRequest(ApiErrorResponse.Create(
                "UNKNOWN_PARAMETER", "Unknown query parameters are not allowed."));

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
}
