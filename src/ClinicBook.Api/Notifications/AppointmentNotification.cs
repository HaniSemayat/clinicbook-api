namespace ClinicBook.Api.Notifications;

public class AppointmentNotification
{
    public string EventType { get; set; } = string.Empty;
    public int AppointmentId { get; set; }
    public string RecipientEmail { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string HtmlBody { get; set; } = string.Empty;
    public DateTime OccurredAtUtc { get; set; } = DateTime.UtcNow;
}
