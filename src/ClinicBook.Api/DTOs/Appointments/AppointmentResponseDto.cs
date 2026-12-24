namespace ClinicBook.Api.DTOs.Appointments;

public class AppointmentResponseDto
{
    public int Id { get; set; }

    public int DoctorId { get; set; }

    public int PatientId { get; set; }

    public DateTimeOffset StartTime { get; set; }

    public DateTimeOffset EndTime { get; set; }

    public string Status { get; set; } = "Confirmed";
}
