namespace ClinicBook.Api.Models;

public class AppointmentSlot
{
    public int Id { get; set; }

    public int DoctorId { get; set; }

    public DateTimeOffset StartTime { get; set; }

    public DateTimeOffset EndTime { get; set; }

    public bool IsBooked { get; set; }
}
