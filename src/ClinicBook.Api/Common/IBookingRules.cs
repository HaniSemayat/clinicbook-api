using ClinicBook.Api.Models;

namespace ClinicBook.Api.Common;

public interface IBookingRules
{
    void Validate(AppointmentSlot slot);
}
