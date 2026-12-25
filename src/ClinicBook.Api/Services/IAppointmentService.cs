using ClinicBook.Api.Common;
using ClinicBook.Api.DTOs.Appointments;

namespace ClinicBook.Api.Services;

public interface IAppointmentService
{
    Task<Result<AppointmentResponseDto>> Create(CreateAppointmentRequestDto request);

    IReadOnlyList<AppointmentResponseDto> GetByPatient(int patientId);

    AppointmentResponseDto? GetById(int id);

    Task<bool> UpdateStatus(int id, string status);

    Task<bool> Cancel(int id);
}


