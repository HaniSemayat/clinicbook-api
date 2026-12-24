namespace ClinicBook.Api.DTOs.AppointmentSlots;

public class AppointmentSlotResponseDto
{
    public int Id { get; set; }

    public int DoctorId { get; set; }

    public DateTimeOffset StartTime { get; set; }

    public DateTimeOffset EndTime { get; set; }

    public bool IsAvailable { get; set; }
}
