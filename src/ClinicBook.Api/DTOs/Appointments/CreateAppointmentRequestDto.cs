using System.ComponentModel.DataAnnotations;

namespace ClinicBook.Api.DTOs.Appointments;

public class CreateAppointmentRequestDto
{
    [Range(1, int.MaxValue, ErrorMessage = "Doctor ID must be greater than zero.")]
    public int DoctorId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Patient ID must be greater than zero.")]
    public int PatientId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Slot ID must be greater than zero.")]
    public int SlotId { get; set; }
}
