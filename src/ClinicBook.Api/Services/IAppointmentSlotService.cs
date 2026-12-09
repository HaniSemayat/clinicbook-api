using ClinicBook.Api.DTOs.AppointmentSlots;

namespace ClinicBook.Api.Services;

public interface IAppointmentSlotService
{
    IReadOnlyList<AppointmentSlotResponseDto> GetAvailableSlots(int doctorId);
}
