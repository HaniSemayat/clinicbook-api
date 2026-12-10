using System.ComponentModel.DataAnnotations;

namespace ClinicBook.Api.DTOs.Appointments;

public class UpdateAppointmentStatusRequestDto
{
    [Required(ErrorMessage = "Appointment status is required.")]
    [RegularExpression(
        "^(?i:Confirmed|Completed)$",
        ErrorMessage = "Status must be Confirmed or Completed. Use the cancellation endpoint to cancel an appointment.")]
    public string Status { get; set; } = string.Empty;
}
