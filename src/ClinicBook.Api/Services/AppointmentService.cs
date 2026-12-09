using ClinicBook.Api.Common;
using ClinicBook.Api.Data;
using ClinicBook.Api.DTOs.Appointments;
using ClinicBook.Api.Models;

namespace ClinicBook.Api.Services;

public class AppointmentService : IAppointmentService
{
    private readonly InMemoryAppointmentStore _store;
    private readonly IAppointmentSlotService _slotService;
    private readonly IDoctorService _doctorService;

    public AppointmentService(
        InMemoryAppointmentStore store,
        IAppointmentSlotService slotService,
        IDoctorService doctorService)
    {
        _store = store;
        _slotService = slotService;
        _doctorService = doctorService;
    }

    public AppointmentResponseDto Create(CreateAppointmentRequestDto request)
    {
        if (request.PatientId < 1)
            throw new ArgumentException("A valid patient ID is required.");

        var doctor = _doctorService.GetById(request.DoctorId);

        if (doctor is null)
            throw new KeyNotFoundException("Doctor was not found.");

        var slot = _slotService
            .GetAvailableSlots(request.DoctorId)
            .FirstOrDefault(s => s.Id == request.SlotId);

        if (slot is null)
            throw new KeyNotFoundException("Appointment slot was not found.");

        if (!slot.IsAvailable)
            throw new SlotUnavailableException("This appointment slot has already been booked.");

        var appointment = new Appointment
        {
            DoctorId = request.DoctorId,
            PatientId = request.PatientId,
            StartTime = slot.StartTime,
            EndTime = slot.EndTime,
            Status = "Confirmed"
        };

        if (!_store.TryCreate(appointment, out var created) || created is null)
            throw new SlotUnavailableException("This appointment slot has already been booked.");

        return ToResponse(created);
    }

    public IReadOnlyList<AppointmentResponseDto> GetByPatient(int patientId)
    {
        return _store.GetByPatient(patientId)
            .Select(ToResponse)
            .ToList();
    }

    public AppointmentResponseDto? GetById(int id)
    {
        var appointment = _store.GetById(id);

        return appointment is null ? null : ToResponse(appointment);
    }

    public bool UpdateStatus(int id, string status)
    {
        var allowedStatuses = new[] { "Confirmed", "Cancelled", "Completed" };

        if (!allowedStatuses.Contains(status, StringComparer.OrdinalIgnoreCase))
            throw new ArgumentException("Status must be Confirmed, Cancelled, or Completed.");

        return _store.UpdateStatus(id, allowedStatuses.First(
            s => s.Equals(status, StringComparison.OrdinalIgnoreCase)));
    }

    private static AppointmentResponseDto ToResponse(Appointment appointment)
    {
        return new AppointmentResponseDto
        {
            Id = appointment.Id,
            DoctorId = appointment.DoctorId,
            PatientId = appointment.PatientId,
            StartTime = appointment.StartTime,
            EndTime = appointment.EndTime,
            Status = appointment.Status
        };
    }
}
