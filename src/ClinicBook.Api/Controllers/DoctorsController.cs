using ClinicBook.Api.Models;
using Microsoft.AspNetCore.Mvc;

namespace ClinicBook.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class DoctorsController : ControllerBase
{
    private static readonly List<Doctor> Doctors =
    [
        new Doctor
        {
            Id = 1,
            FullName = "Dr. Hayat Tesfaye",
            Specialization = "General",
            ConsultationFee = 300m,
            Address = "Bole, Addis Ababa"
        },
        new Doctor
        {
            Id = 2,
            FullName = "Dr. Samuel Bekele",
            Specialization = "Pediatrics",
            ConsultationFee = 400m,
            Address = "Kazanchis, Addis Ababa"
        },
        new Doctor
        {
            Id = 3,
            FullName = "Dr. Meron Alemu",
            Specialization = "Gynecology",
            ConsultationFee = 500m,
            Address = "Piassa, Addis Ababa"
        },
        new Doctor
        {
            Id = 4,
            FullName = "Dr. Dawit Girma",
            Specialization = "Dermatology",
            ConsultationFee = 450m,
            Address = "Megenagna, Addis Ababa"
        },
        new Doctor
        {
            Id = 5,
            FullName = "Dr. Selamawit Kebede",
            Specialization = "Cardiology",
            ConsultationFee = 600m,
            Address = "CMC, Addis Ababa"
        }
    ];

    [HttpGet]
    public IActionResult GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        if (page < 1 || pageSize < 1 || pageSize > 50)
        {
            return BadRequest(new
            {
                Message = "Page must be at least 1 and pageSize must be between 1 and 50."
            });
        }

        var totalCount = Doctors.Count;

        var pagedDoctors = Doctors
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        return Ok(new
        {
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount,
            TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize),
            Data = pagedDoctors
        });
    }

    [HttpGet("{id:int}")]
    public IActionResult GetById(int id)
    {
        var doctor = Doctors.FirstOrDefault(d => d.Id == id);

        if (doctor is null)
        {
            return NotFound(new
            {
                Message = $"Doctor with ID {id} was not found."
            });
        }

        return Ok(doctor);
    }
}

