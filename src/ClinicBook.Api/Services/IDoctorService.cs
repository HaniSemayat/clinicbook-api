using ClinicBook.Api.DTOs.Doctors;

namespace ClinicBook.Api.Services;

public interface IDoctorService
{
    (IReadOnlyList<DoctorResponseDto> Doctors, int TotalCount) GetAll(
        int page,
        int pageSize,
        string? specialization = null);

    DoctorResponseDto? GetById(int id);
}
