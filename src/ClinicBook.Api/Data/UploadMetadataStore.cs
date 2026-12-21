namespace ClinicBook.Api.Data;

public record StoredFileMetadata(
    int ResourceId,
    string StoredName,
    string OriginalName,
    string ContentType);

public class UploadMetadataStore
{
    private readonly object _lock = new();

    private readonly Dictionary<int, StoredFileMetadata> _doctorPhotos = [];
    private readonly Dictionary<int, StoredFileMetadata> _appointmentPhotos = [];

    public StoredFileMetadata? GetDoctorPhoto(int doctorId)
    {
        lock (_lock)
            return _doctorPhotos.GetValueOrDefault(doctorId);
    }

    public StoredFileMetadata? GetAppointmentPhoto(int appointmentId)
    {
        lock (_lock)
            return _appointmentPhotos.GetValueOrDefault(appointmentId);
    }

    public StoredFileMetadata? SetDoctorPhoto(StoredFileMetadata metadata)
    {
        lock (_lock)
        {
            _doctorPhotos.TryGetValue(metadata.ResourceId, out var previous);
            _doctorPhotos[metadata.ResourceId] = metadata;
            return previous;
        }
    }

    public StoredFileMetadata? SetAppointmentPhoto(StoredFileMetadata metadata)
    {
        lock (_lock)
        {
            _appointmentPhotos.TryGetValue(metadata.ResourceId, out var previous);
            _appointmentPhotos[metadata.ResourceId] = metadata;
            return previous;
        }
    }
}
