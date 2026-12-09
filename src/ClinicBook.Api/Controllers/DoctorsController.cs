using ClinicBook.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace ClinicBook.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class DoctorsController : ControllerBase
{
    private readonly IDoctorService _doctorService;
    private readonly IAppointmentSlotService _slotService;

    public DoctorsController(
        IDoctorService doctorService,
        IAppointmentSlotService slotService)
    {
        _doctorService = doctorService;
        _slotService = slotService;
    }

    [HttpGet]
    public IActionResult GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? specialization = null)
    {
        if (page < 1 || pageSize < 1 || pageSize > 50)
        {
            return BadRequest(new
            {
                Message = "Page must be at least 1 and pageSize must be between 1 and 50."
            });
        }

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

    [HttpGet("{id:int}")]
    public IActionResult GetById(int id)
    {
        var doctor = _doctorService.GetById(id);

        if (doctor is null)
        {
            return NotFound(new
            {
                Message = $"Doctor with ID {id} was not found."
            });
        }

        return Ok(doctor);
    }

    [HttpGet("{id:int}/slots")]
    public IActionResult GetAvailableSlots(int id)
    {
        var doctor = _doctorService.GetById(id);

        if (doctor is null)
        {
            return NotFound(new
            {
                Message = $"Doctor with ID {id} was not found."
            });
        }

        var slots = _slotService.GetAvailableSlots(id);

        return Ok(new
        {
            DoctorId = id,
            DoctorName = doctor.FullName,
            TotalAvailableSlots = slots.Count,
            Data = slots
        });
    }
}
