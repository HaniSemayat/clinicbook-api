using System.Net;
using ClinicBook.Api.Data;
using ClinicBook.Api.DTOs.Appointments;
using ClinicBook.Api.Notifications;

namespace ClinicBook.Api.Services;

public class AppointmentNotificationService
    : IAppointmentNotificationService
{
    private static readonly TimeSpan EastAfricaOffset =
        TimeSpan.FromHours(3);

    private readonly InMemoryUserStore _userStore;
    private readonly IDoctorService _doctorService;
    private readonly INotificationSender _sender;
    private readonly ILogger<AppointmentNotificationService> _logger;

    public AppointmentNotificationService(
        InMemoryUserStore userStore,
        IDoctorService doctorService,
        INotificationSender sender,
        ILogger<AppointmentNotificationService> logger)
    {
        _userStore = userStore;
        _doctorService = doctorService;
        _sender = sender;
        _logger = logger;
    }

    public void NotifyBooked(AppointmentResponseDto appointment)
    {
        SendNotification(
            appointment,
            "AppointmentBooked",
            "Your ClinicBook appointment is confirmed",
            "Your appointment has been successfully booked.");
    }

    public void NotifyCancelled(AppointmentResponseDto appointment)
    {
        SendNotification(
            appointment,
            "AppointmentCancelled",
            "Your ClinicBook appointment was cancelled",
            "Your appointment has been cancelled successfully.");
    }

    public void NotifyStatusChanged(AppointmentResponseDto appointment)
    {
        SendNotification(
            appointment,
            "AppointmentStatusChanged",
            "Your ClinicBook appointment status was updated",
            $"Your appointment status is now {appointment.Status}.");
    }

    private void SendNotification(
        AppointmentResponseDto appointment,
        string eventType,
        string subject,
        string message)
    {
        var patient = _userStore.FindById(appointment.PatientId);

        if (patient is null)
        {
            _logger.LogWarning(
                "Notification {EventType} was skipped because patient {PatientId} was not found.",
                eventType,
                appointment.PatientId);

            return;
        }

        if (string.IsNullOrWhiteSpace(patient.Email))
        {
            _logger.LogWarning(
                "Notification {EventType} was skipped because patient {PatientId} has no email address.",
                eventType,
                appointment.PatientId);

            return;
        }

        var doctor = _doctorService.GetById(appointment.DoctorId);

        var patientName = WebUtility.HtmlEncode(patient.FullName);
        var doctorName = WebUtility.HtmlEncode(
            doctor?.FullName ?? "Your doctor");

        var safeMessage = WebUtility.HtmlEncode(message);
        var appointmentTime = FormatEastAfricaTime(appointment.StartTime);
        var safeAppointmentTime = WebUtility.HtmlEncode(appointmentTime);

        var htmlBody = $"""
            <html>
            <body>
                <h2>ClinicBook</h2>
                <p>Hello {patientName},</p>
                <p>{safeMessage}</p>
                <p><strong>Appointment ID:</strong> {appointment.Id}</p>
                <p><strong>Doctor:</strong> {doctorName}</p>
                <p><strong>Date and time:</strong> {safeAppointmentTime}</p>
                <p><strong>Status:</strong> {WebUtility.HtmlEncode(appointment.Status)}</p>
                <p>Thank you for using ClinicBook.</p>
            </body>
            </html>
            """;

        var notification = new AppointmentNotification
        {
            EventType = eventType,
            AppointmentId = appointment.Id,
            RecipientEmail = patient.Email,
            Subject = subject,
            HtmlBody = htmlBody,
            OccurredAtUtc = DateTime.UtcNow
        };

        try
        {
            _sender.Send(notification);

            _logger.LogInformation(
                "Notification event {EventType} processed for appointment {AppointmentId}.",
                eventType,
                appointment.Id);
        }
        catch (Exception ex)
        {
            // Notification failure must not undo an appointment operation.
            _logger.LogError(
                ex,
                "Notification {EventType} failed for appointment {AppointmentId}.",
                eventType,
                appointment.Id);
        }

        // SMS is deliberately not sent: ApplicationUser currently has
        // no phone-number property and no SMS provider is configured.
        _logger.LogInformation(
            "SMS notification skipped for patient {PatientId}: phone number and SMS provider are not configured.",
            patient.Id);
    }

    private static string FormatEastAfricaTime(DateTime value)
    {
        DateTimeOffset appointmentTime;

        if (value.Kind == DateTimeKind.Utc)
        {
            appointmentTime = new DateTimeOffset(value);
        }
        else if (value.Kind == DateTimeKind.Local)
        {
            appointmentTime = new DateTimeOffset(value);
        }
        else
        {
            // Existing appointment slots use local/unspecified DateTime
            // values. Interpret these using the server's local timezone.
            appointmentTime = new DateTimeOffset(
                DateTime.SpecifyKind(value, DateTimeKind.Local));
        }

        return appointmentTime
            .ToOffset(EastAfricaOffset)
            .ToString("dddd, dd MMMM yyyy 'at' HH:mm 'EAT'");
    }
}
