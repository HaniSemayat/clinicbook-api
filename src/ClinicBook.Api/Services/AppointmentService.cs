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

    public Result<AppointmentResponseDto> Create(CreateAppointmentRequestDto request)
    {
        if (request.DoctorId < 1)
            return Result<AppointmentResponseDto>.Failure(
                "VALIDATION_ERROR", "A valid doctor ID is required.");

        if (request.PatientId < 1)
            return Result<AppointmentResponseDto>.Failure(
                "VALIDATION_ERROR", "A valid patient ID is required.");

        if (request.SlotId < 1)
            return Result<AppointmentResponseDto>.Failure(
                "VALIDATION_ERROR", "A valid slot ID is required.");

        var doctor = _doctorService.GetById(request.DoctorId);

        if (doctor is null)
            return Result<AppointmentResponseDto>.Failure(
                "DOCTOR_NOT_FOUND", "Doctor was not found.");

        var slot = _slotService
            .GetAvailableSlots(request.DoctorId)
            .FirstOrDefault(s => s.Id == request.SlotId);

        if (slot is null)
            return Result<AppointmentResponseDto>.Failure(
                "SLOT_NOT_FOUND", "Appointment slot was not found.");

        if (!slot.IsAvailable)
            return Result<AppointmentResponseDto>.Failure(
                "SLOT_TAKEN", "This appointment slot has already been booked.");

        if (slot.StartTime <= DateTime.Now)
            return Result<AppointmentResponseDto>.Failure(
                "VALIDATION_ERROR", "Cannot book an appointment in the past.");

        var appointment = new Appointment
        {
            DoctorId = request.DoctorId,
            PatientId = request.PatientId,
            StartTime = slot.StartTime,
            EndTime = slot.EndTime,
            Status = "Confirmed"
        };

        if (!_store.TryCreate(appointment, out var created) || created is null)
            return Result<AppointmentResponseDto>.Failure(
                "SLOT_TAKEN", "This appointment slot has already been booked.");

        return Result<AppointmentResponseDto>.Success(ToResponse(created));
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
        var allowedStatuses = new[] { "Confirmed", "Completed" };

        if (!allowedStatuses.Contains(status, StringComparer.OrdinalIgnoreCase))
            throw new ArgumentException(
                "Status must be Confirmed or Completed. Use the cancellation endpoint to cancel an appointment.");

        return _store.UpdateStatus(id, allowedStatuses.First(
            s => s.Equals(status, StringComparison.OrdinalIgnoreCase)));
    }

    public bool Cancel(int id)
    {
        var appointment = _store.GetById(id);

        if (appointment is null)
            return false;

        if (appointment.Status == "Cancelled")
            return true;

        if (appointment.Status == "Completed")
            throw new InvalidOperationException(
                "A completed appointment cannot be cancelled.");

        var timeUntilAppointment = appointment.StartTime - DateTime.Now;

        if (timeUntilAppointment < TimeSpan.FromHours(2))
        {
            throw new CancellationWindowClosedException(
                "Appointments must be cancelled at least two hours before their start time.");
        }

        return _store.UpdateStatus(id, "Cancelled");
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
