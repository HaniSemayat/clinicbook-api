using ClinicBook.Api.Common;
using ClinicBook.Api.Data;
using ClinicBook.Api.DTOs.AppointmentSlots;

namespace ClinicBook.Api.Services;

public class AppointmentSlotService : IAppointmentSlotService
{
    private readonly InMemoryAppointmentStore _store;

    public AppointmentSlotService(InMemoryAppointmentStore store)
    {
        _store = store;
    }

    public IReadOnlyList<AppointmentSlotResponseDto> GetAvailableSlots(int doctorId)
    {
        var slots = new List<AppointmentSlotResponseDto>();
        var today = EastAfricaTime.Now.Date;
        var slotId = 1;

        for (var dayOffset = 0; dayOffset < 7; dayOffset++)
        {
            var date = today.AddDays(dayOffset);

            if (date.DayOfWeek == DayOfWeek.Sunday)
                continue;

            var openingTime = EastAfricaTime.At(date, 8, 30);
            var closingTime = EastAfricaTime.At(date, 17, 0);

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
                    IsAvailable = !_store.IsBooked(doctorId, start)
                });
            }
        }

        return slots;
    }
}
