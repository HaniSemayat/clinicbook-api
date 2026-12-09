using ClinicBook.Api.DTOs.AppointmentSlots;

namespace ClinicBook.Api.Services;

public class AppointmentSlotService : IAppointmentSlotService
{
    public IReadOnlyList<AppointmentSlotResponseDto> GetAvailableSlots(int doctorId)
    {
        var slots = new List<AppointmentSlotResponseDto>();
        var slotId = 1;

        for (var dayOffset = 0; dayOffset < 7; dayOffset++)
        {
            var date = DateTime.Today.AddDays(dayOffset);

            if (date.DayOfWeek == DayOfWeek.Sunday)
                continue;

            var openingTime = date.AddHours(8).AddMinutes(30);
            var closingTime = date.AddHours(17);

            for (var start = openingTime;
                 start.AddMinutes(30) <= closingTime;
                 start = start.AddMinutes(30))
            {
                slots.Add(new AppointmentSlotResponseDto
                {
                    Id = slotId++,
                    DoctorId = doctorId,
                    StartTime = start,
                    EndTime = start.AddMinutes(30),
                    IsAvailable = true
                });
            }
        }

        return slots;
    }
}
