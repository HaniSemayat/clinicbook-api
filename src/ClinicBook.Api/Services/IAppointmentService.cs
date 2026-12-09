using ClinicBook.Api.DTOs.Appointments;

namespace ClinicBook.Api.Services;

public interface IAppointmentService
{
    AppointmentResponseDto Create(CreateAppointmentRequestDto request);

    IReadOnlyList<AppointmentResponseDto> GetByPatient(int patientId);

    AppointmentResponseDto? GetById(int id);

    bool UpdateStatus(int id, string status);

    bool Cancel(int id);
}
