using ClinicBook.Api.DTOs.Appointments;

namespace ClinicBook.Api.Services;

public interface IAppointmentNotificationService
{
    Task NotifyBookedAsync(AppointmentResponseDto appointment);

    Task NotifyCancelledAsync(AppointmentResponseDto appointment);

    Task NotifyStatusChangedAsync(AppointmentResponseDto appointment);
}

