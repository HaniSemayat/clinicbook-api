namespace ClinicBook.Api.DTOs.Appointments;

public class AppointmentRealtimeEventDto
{
    public int AppointmentId { get; set; }
    public int DoctorId { get; set; }
    public DateTimeOffset StartTime { get; set; }
    public DateTimeOffset EndTime { get; set; }
    public string Status { get; set; } = "Confirmed";
    public DateTimeOffset OccurredAtUtc { get; set; }
}
