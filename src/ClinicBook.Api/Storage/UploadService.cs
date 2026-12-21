using ClinicBook.Api.Data;

namespace ClinicBook.Api.Storage;

public class UploadService
{
    private readonly IFileStorage _fileStorage;
    private readonly UploadMetadataStore _metadataStore;

    public UploadService(
        IFileStorage fileStorage,
        UploadMetadataStore metadataStore)
    {
        _fileStorage = fileStorage;
        _metadataStore = metadataStore;
    }

    public async Task<UploadValidationResult> SaveDoctorPhotoAsync(
        int doctorId,
        IFormFile file,
        CancellationToken ct)
    {
        var validation = await UploadFileValidator.ValidateAsync(file, ct);

        if (!validation.IsValid)
            return validation;

        return await SaveAsync(
            doctorId,
            file,
            validation,
            _metadataStore.SetDoctorPhoto,
            _metadataStore.GetDoctorPhoto,
            ct);
    }

    public async Task<UploadValidationResult> SaveAppointmentPhotoAsync(
        int appointmentId,
        IFormFile file,
        CancellationToken ct)
    {
        var validation = await UploadFileValidator.ValidateAsync(file, ct);

        if (!validation.IsValid)
            return validation;

        return await SaveAsync(
            appointmentId,
            file,
            validation,
            _metadataStore.SetAppointmentPhoto,
            _metadataStore.GetAppointmentPhoto,
            ct);
    }

    public StoredFileMetadata? GetDoctorPhoto(int doctorId) =>
        _metadataStore.GetDoctorPhoto(doctorId);

    public StoredFileMetadata? GetAppointmentPhoto(int appointmentId) =>
        _metadataStore.GetAppointmentPhoto(appointmentId);

    public Task<Stream?> OpenAsync(
        StoredFileMetadata metadata,
        CancellationToken ct) =>
        _fileStorage.OpenAsync(metadata.StoredName, ct);

    private async Task<UploadValidationResult> SaveAsync(
        int resourceId,
        IFormFile file,
        UploadValidationResult validation,
        Func<StoredFileMetadata, StoredFileMetadata?> replaceMetadata,
        Func<int, StoredFileMetadata?> getMetadata,
        CancellationToken ct)
    {
        var storedName = $"{Guid.NewGuid():N}{validation.Extension}";
        var originalName = Path.GetFileName(file.FileName);

        if (originalName.Length > 255)
            originalName = originalName[..255];

        var metadata = new StoredFileMetadata(
            resourceId,
            storedName,
            originalName,
            validation.ContentType!);

        await using var stream = file.OpenReadStream();

        try
        {
            await _fileStorage.SaveAsync(stream, storedName, ct);

            var previous = replaceMetadata(metadata);

            if (previous is not null)
            {
                try
                {
                    await _fileStorage.DeleteAsync(previous.StoredName, ct);
                }
                catch (IOException)
                {
                    // The new file is already registered.
                    // A leftover old file can be cleaned up later.
                }
            }

            return validation;
        }
        catch
        {
            // Do not leave an unregistered file behind.
            await _fileStorage.DeleteAsync(storedName, CancellationToken.None);
            throw;
        }
    }
}
