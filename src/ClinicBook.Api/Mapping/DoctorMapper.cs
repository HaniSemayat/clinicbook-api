using ClinicBook.Api.DTOs.Doctors;
using ClinicBook.Api.Models;

namespace ClinicBook.Api.Mapping;

public static class DoctorMapper
{
    public static DoctorResponseDto ToResponseDto(Doctor doctor)
    {
        return new DoctorResponseDto
        {
            Id = doctor.Id,
            FullName = doctor.FullName,
            Specialization = doctor.Specialization,
            ConsultationFee = doctor.ConsultationFee,
            Address = doctor.Address,
            IsActive = doctor.IsActive
        };
    }
}
