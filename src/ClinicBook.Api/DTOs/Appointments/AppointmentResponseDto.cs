namespace ClinicBook.Api.DTOs.Appointments;

public class AppointmentResponseDto
{
    public int Id { get; set; }

    public int DoctorId { get; set; }

    public int PatientId { get; set; }

    public DateTime StartTime { get; set; }

    public DateTime EndTime { get; set; }

    public string Status { get; set; } = "Confirmed";
}
