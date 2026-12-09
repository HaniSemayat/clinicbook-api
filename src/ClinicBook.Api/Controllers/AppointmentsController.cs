using ClinicBook.Api.Common;
using ClinicBook.Api.DTOs.Appointments;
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
        try
        {
            var appointment = _appointmentService.Create(request);

            return CreatedAtAction(
                nameof(GetById),
                new { id = appointment.Id },
                appointment);
        }
        catch (SlotUnavailableException ex)
        {
            return Conflict(new { Message = ex.Message });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { Message = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { Message = ex.Message });
        }
    }

    [HttpGet("{id:int}")]
    public IActionResult GetById(int id)
    {
        var appointment = _appointmentService.GetById(id);

        if (appointment is null)
            return NotFound(new { Message = $"Appointment {id} was not found." });

        return Ok(appointment);
    }

    [HttpGet("patient/{patientId:int}")]
    public IActionResult GetByPatient(int patientId)
    {
        if (patientId < 1)
            return BadRequest(new { Message = "Patient ID must be greater than zero." });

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
        try
        {
            var updated = _appointmentService.UpdateStatus(id, request.Status);

            if (!updated)
                return NotFound(new { Message = $"Appointment {id} was not found." });

            return NoContent();
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { Message = ex.Message });
        }
    }
}
