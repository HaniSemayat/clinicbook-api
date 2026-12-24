using ClinicBook.Api.Models;

namespace ClinicBook.Api.Data;

public class InMemoryAppointmentStore
{
    private readonly object _lock = new();
    private readonly List<Appointment> _appointments = [];
    private readonly HashSet<string> _bookedSlots = [];
    private int _nextId = 1;

    private static string GetSlotKey(int doctorId, DateTimeOffset startTime)
    {
        return $"{doctorId}:{startTime.UtcDateTime.Ticks}";
    }

    public bool IsBooked(int doctorId, DateTimeOffset startTime)
    {
        lock (_lock)
        {
            return _bookedSlots.Contains(GetSlotKey(doctorId, startTime));
        }
    }

    public bool TryCreate(Appointment appointment, out Appointment? created)
    {
        lock (_lock)
        {
            var key = GetSlotKey(appointment.DoctorId, appointment.StartTime);

            if (_bookedSlots.Contains(key))
            {
                created = null;
                return false;
            }

            appointment.Id = _nextId++;
            _appointments.Add(appointment);
            _bookedSlots.Add(key);

            created = appointment;
            return true;
        }
    }

    public IReadOnlyList<Appointment> GetByPatient(int patientId)
    {
        lock (_lock)
        {
            return _appointments
                .Where(a => a.PatientId == patientId)
                .OrderBy(a => a.StartTime)
                .ToList();
        }
    }

    public Appointment? GetById(int id)
    {
        lock (_lock)
        {
            return _appointments.FirstOrDefault(a => a.Id == id);
        }
    }

    public bool UpdateStatus(int id, string status)
    {
        lock (_lock)
        {
            var appointment = _appointments.FirstOrDefault(a => a.Id == id);

            if (appointment is null)
                return false;

            appointment.Status = status;
            return true;
        }
    }
}

