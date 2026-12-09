using ClinicBook.Api.Common;
using ClinicBook.Api.Models;

// 1. Create our sample doctor and patient.
var doctor = new Doctor
{
    Id = 1,
    FullName = "Dr. Hayat Tesfaye",
    Specialization = "General",
    ConsultationFee = 300m,
    Address = "Bole, Addis Ababa"
};

var patient = new Patient
{
    Id = 1,
    FullName = "Abebe Kebede",
    PhoneNumber = "0912345678"
};

// 2. Find the next day that the clinic is open.
var clinicDay = DateTime.Today;

while (clinicDay.DayOfWeek == DayOfWeek.Sunday)
{
    clinicDay = clinicDay.AddDays(1);
}

// 3. Create sample appointment slots.
var slots = new List<AppointmentSlot>
{
    new()
    {
        Id = 1,
        DoctorId = doctor.Id,
        StartTime = clinicDay.AddHours(9),
        EndTime = clinicDay.AddHours(9).AddMinutes(30)
    },
    new()
    {
        Id = 2,
        DoctorId = doctor.Id,
        StartTime = clinicDay.AddHours(9).AddMinutes(30),
        EndTime = clinicDay.AddHours(10)
    },
    new()
    {
        Id = 3,
        DoctorId = doctor.Id,
        StartTime = clinicDay.AddHours(16).AddMinutes(30),
        EndTime = clinicDay.AddHours(17)
    },
    new()
    {
        Id = 4,
        DoctorId = doctor.Id,
        StartTime = clinicDay.AddHours(17),
        EndTime = clinicDay.AddHours(17).AddMinutes(30)
    }
};

var bookingRules = new DefaultBookingRules();

// 4. Use LINQ to find available slots for this doctor.
var availableSlots = slots
    .Where(slot =>
        slot.DoctorId == doctor.Id &&
        slot.StartTime.Date == clinicDay.Date &&
        !slot.IsBooked &&
        slot.StartTime.TimeOfDay >= new TimeSpan(8, 30, 0) &&
        slot.EndTime.TimeOfDay <= new TimeSpan(17, 0, 0))
    .OrderBy(slot => slot.StartTime)
    .ToList();

Console.WriteLine("===== CLINICBOOK APPOINTMENT SYSTEM =====");
Console.WriteLine($"Doctor: {doctor.FullName}");
Console.WriteLine($"Patient: {patient.FullName}");
Console.WriteLine($"Date: {clinicDay:dddd, dd MMMM yyyy}");

Console.WriteLine("\nAVAILABLE APPOINTMENT SLOTS:");

foreach (var slot in availableSlots)
{
    Console.WriteLine(
        $"Slot {slot.Id}: {slot.StartTime:HH:mm} - {slot.EndTime:HH:mm}");
}

// 5. Book the first available slot.
var selectedSlot = availableSlots.First();

Console.WriteLine("\nBOOKING APPOINTMENT...");

try
{
    bookingRules.Validate(selectedSlot);

    selectedSlot.IsBooked = true;

    var appointment = new Appointment
    {
        Id = 1,
        DoctorId = doctor.Id,
        PatientId = patient.Id,
        StartTime = selectedSlot.StartTime,
        EndTime = selectedSlot.EndTime,
        Status = "Confirmed"
    };

    Console.WriteLine("BOOKING SUCCESSFUL!");
    Console.WriteLine($"Appointment ID: {appointment.Id}");
    Console.WriteLine($"Status: {appointment.Status}");
    Console.WriteLine(
        $"Time: {appointment.StartTime:HH:mm} - {appointment.EndTime:HH:mm}");
}
catch (Exception ex)
{
    Console.WriteLine($"BOOKING FAILED: {ex.Message}");
}

// 6. Try booking the same slot again.
Console.WriteLine("\nTESTING DOUBLE BOOKING...");

try
{
    bookingRules.Validate(selectedSlot);
    selectedSlot.IsBooked = true;

    Console.WriteLine("Booking accepted.");
}
catch (SlotUnavailableException ex)
{
    Console.WriteLine($"DOUBLE BOOKING REJECTED: {ex.Message}");
}

// 7. Try booking outside clinic hours.
Console.WriteLine("\nTESTING OUTSIDE CLINIC HOURS...");

var invalidSlot = slots.First(slot => slot.Id == 4);

try
{
    bookingRules.Validate(invalidSlot);
    Console.WriteLine("Booking accepted.");
}
catch (InvalidAppointmentTimeException ex)
{
    Console.WriteLine($"INVALID TIME REJECTED: {ex.Message}");
}

Console.WriteLine("\n===== TESTING COMPLETE =====");
