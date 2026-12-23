using ClinicBook.Api.DTOs.Appointments;

namespace ClinicBook.Api.Services;

public interface IAppointmentNotificationService
{
    void NotifyBooked(AppointmentResponseDto appointment);

    void NotifyCancelled(AppointmentResponseDto appointment);

    void NotifyStatusChanged(AppointmentResponseDto appointment);
}
