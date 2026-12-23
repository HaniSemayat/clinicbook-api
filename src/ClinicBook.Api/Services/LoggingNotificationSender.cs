using ClinicBook.Api.Notifications;

namespace ClinicBook.Api.Services;

public class LoggingNotificationSender : INotificationSender
{
    private readonly ILogger<LoggingNotificationSender> _logger;

    public LoggingNotificationSender(
        ILogger<LoggingNotificationSender> logger)
    {
        _logger = logger;
    }

    public void Send(AppointmentNotification notification)
    {
        _logger.LogInformation(
            """
            SIMULATED EMAIL NOTIFICATION
            Event: {EventType}
            Appointment ID: {AppointmentId}
            Recipient: {RecipientEmail}
            Subject: {Subject}
            HTML Body: {HtmlBody}
            """,
            notification.EventType,
            notification.AppointmentId,
            notification.RecipientEmail,
            notification.Subject,
            notification.HtmlBody);
    }
}
