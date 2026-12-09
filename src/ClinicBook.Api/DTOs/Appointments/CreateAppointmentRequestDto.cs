namespace ClinicBook.Api.DTOs.Appointments;

public class CreateAppointmentRequestDto
{
    public int DoctorId { get; set; }

    public int PatientId { get; set; }

    public int SlotId { get; set; }
}
