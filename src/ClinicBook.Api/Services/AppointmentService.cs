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
    private readonly IAppointmentNotificationService _notifications;

    public AppointmentService(
        InMemoryAppointmentStore store,
        IAppointmentSlotService slotService,
        IDoctorService doctorService,
        IAppointmentNotificationService notifications)
    {
        _store = store;
        _slotService = slotService;
        _doctorService = doctorService;
        _notifications = notifications;
    }

    public async Task<Result<AppointmentResponseDto>> Create(
        CreateAppointmentRequestDto request)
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
                "SLOT_TAKEN",
                "This appointment slot has already been booked.");

        if (slot.StartTime <= EastAfricaTime.Now)
            return Result<AppointmentResponseDto>.Failure(
                "VALIDATION_ERROR",
                "Cannot book an appointment in the past.");

        var appointment = new Appointment
        {
            DoctorId = request.DoctorId,
            PatientId = request.PatientId,
            StartTime = slot.StartTime,
            EndTime = slot.EndTime,
            Status = "Confirmed"
        };

        if (!_store.TryCreate(appointment, out var created) ||
            created is null)
        {
            return Result<AppointmentResponseDto>.Failure(
                "SLOT_TAKEN",
                "This appointment slot has already been booked.");
        }

        var response = ToResponse(created);

        await _notifications.NotifyBookedAsync(response);

        return Result<AppointmentResponseDto>.Success(response);
    }

    public IReadOnlyList<AppointmentResponseDto> GetByPatient(
        int patientId)
    {
        return _store.GetByPatient(patientId)
            .Select(ToResponse)
            .ToList();
    }

    public AppointmentResponseDto? GetById(int id)
    {
        var appointment = _store.GetById(id);

        return appointment is null
            ? null
            : ToResponse(appointment);
    }

    public async Task<bool> UpdateStatus(int id, string status)
    {
        var allowedStatuses = new[] { "Confirmed", "Completed" };

        if (!allowedStatuses.Contains(
            status,
            StringComparer.OrdinalIgnoreCase))
        {
            throw new ArgumentException(
                "Status must be Confirmed or Completed. Use the cancellation endpoint to cancel an appointment.");
        }

        var normalizedStatus = allowedStatuses.First(
            s => s.Equals(
                status,
                StringComparison.OrdinalIgnoreCase));

        var existing = _store.GetById(id);

        if (existing is null)
            return false;

        if (existing.Status.Equals(
            normalizedStatus,
            StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }

        var updated = _store.UpdateStatus(id, normalizedStatus);

        if (updated)
        {
            var appointment = _store.GetById(id);

            if (appointment is not null)
                await _notifications.NotifyStatusChangedAsync(ToResponse(appointment));
        }

        return updated;
    }

    public async Task<bool> Cancel(int id)
    {
        var appointment = _store.GetById(id);

        if (appointment is null)
            return false;

        if (appointment.Status == "Cancelled")
            return true;

        if (appointment.Status == "Completed")
        {
            throw new InvalidOperationException(
                "A completed appointment cannot be cancelled.");
        }

        var timeUntilAppointment =
            appointment.StartTime - EastAfricaTime.Now;

        if (timeUntilAppointment < TimeSpan.FromHours(2))
        {
            throw new CancellationWindowClosedException(
                "Appointments must be cancelled at least two hours before their start time.");
        }

        var cancelled = _store.UpdateStatus(id, "Cancelled");

        if (cancelled)
        {
            var updatedAppointment = _store.GetById(id);

            if (updatedAppointment is not null)
                await _notifications.NotifyCancelledAsync(
                    ToResponse(updatedAppointment));
        }

        return cancelled;
    }

    private static AppointmentResponseDto ToResponse(
        Appointment appointment)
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







