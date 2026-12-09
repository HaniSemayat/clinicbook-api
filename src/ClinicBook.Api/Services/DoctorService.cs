using ClinicBook.Api.DTOs.Doctors;
using ClinicBook.Api.Mapping;
using ClinicBook.Api.Models;

namespace ClinicBook.Api.Services;

public class DoctorService : IDoctorService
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

    public (IReadOnlyList<DoctorResponseDto> Doctors, int TotalCount) GetAll(
        int page,
        int pageSize,
        string? specialization = null)
    {
        IEnumerable<Doctor> query = Doctors.Where(d => d.IsActive);

        if (!string.IsNullOrWhiteSpace(specialization))
        {
            query = query.Where(d =>
                d.Specialization.Equals(
                    specialization.Trim(),
                    StringComparison.OrdinalIgnoreCase));
        }

        var filteredDoctors = query.ToList();
        var totalCount = filteredDoctors.Count;

        var pagedDoctors = filteredDoctors
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(DoctorMapper.ToResponseDto)
            .ToList();

        return (pagedDoctors, totalCount);
    }

    public DoctorResponseDto? GetById(int id)
    {
        var doctor = Doctors.FirstOrDefault(
            d => d.Id == id && d.IsActive);

        return doctor is null
            ? null
            : DoctorMapper.ToResponseDto(doctor);
    }
}
