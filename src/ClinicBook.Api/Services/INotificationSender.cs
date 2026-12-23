using ClinicBook.Api.Notifications;

namespace ClinicBook.Api.Services;

public interface INotificationSender
{
    void Send(AppointmentNotification notification);
}
