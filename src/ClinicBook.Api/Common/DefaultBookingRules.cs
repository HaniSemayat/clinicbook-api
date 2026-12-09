using ClinicBook.Api.Models;

namespace ClinicBook.Api.Common;

public class DefaultBookingRules : IBookingRules
{
    public void Validate(AppointmentSlot slot)
    {
        if (slot.IsBooked)
        {
            throw new SlotUnavailableException(
                "This appointment slot has already been booked.");
        }

        if (slot.StartTime.Date != slot.EndTime.Date)
        {
            throw new InvalidAppointmentTimeException(
                "An appointment cannot extend into another day.");
        }

        if (slot.StartTime.DayOfWeek == DayOfWeek.Sunday)
        {
            throw new InvalidAppointmentTimeException(
                "The clinic is closed on Sundays.");
        }

        if (slot.EndTime <= slot.StartTime ||
            slot.EndTime - slot.StartTime != TimeSpan.FromMinutes(30))
        {
            throw new InvalidAppointmentTimeException(
                "Appointments must last exactly 30 minutes.");
        }

        if (slot.StartTime.TimeOfDay < new TimeSpan(8, 30, 0) ||
            slot.EndTime.TimeOfDay > new TimeSpan(17, 0, 0))
        {
            throw new InvalidAppointmentTimeException(
                "Appointments must be between 08:30 and 17:00.");
        }
    }
}
