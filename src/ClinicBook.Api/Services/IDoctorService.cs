using ClinicBook.Api.Models;

namespace ClinicBook.Api.Services;

public interface IDoctorService
{
    (IReadOnlyList<Doctor> Doctors, int TotalCount) GetAll(int page, int pageSize);

    Doctor? GetById(int id);
}
