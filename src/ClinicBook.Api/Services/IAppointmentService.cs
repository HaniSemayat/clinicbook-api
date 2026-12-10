using ClinicBook.Api.Common;
using ClinicBook.Api.DTOs.Appointments;

namespace ClinicBook.Api.Services;

public interface IAppointmentService
{
    Result<AppointmentResponseDto> Create(CreateAppointmentRequestDto request);

    IReadOnlyList<AppointmentResponseDto> GetByPatient(int patientId);

    AppointmentResponseDto? GetById(int id);

    bool UpdateStatus(int id, string status);

    bool Cancel(int id);
}
