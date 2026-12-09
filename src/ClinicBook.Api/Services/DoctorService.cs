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

    public (IReadOnlyList<Doctor> Doctors, int TotalCount) GetAll(
        int page,
        int pageSize)
    {
        var totalCount = Doctors.Count;

        var pagedDoctors = Doctors
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        return (pagedDoctors, totalCount);
    }

    public Doctor? GetById(int id)
    {
        return Doctors.FirstOrDefault(d => d.Id == id);
    }
}
