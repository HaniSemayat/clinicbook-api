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
        }
        catch
        {
            // Clean up a partially saved file without masking the original error.
            try
            {
                await _fileStorage.DeleteAsync(
                    storedName,
                    CancellationToken.None);
            }
            catch
            {
                // Preserve the original save exception.
            }

            throw;
        }

        StoredFileMetadata? previous;

        try
        {
            previous = replaceMetadata(metadata);
        }
        catch
        {
            // Metadata was not registered, so the new file is not in use.
            try
            {
                await _fileStorage.DeleteAsync(
                    storedName,
                    CancellationToken.None);
            }
            catch
            {
                // Preserve the original metadata exception.
            }

            throw;
        }

        // Metadata now points to the new file. Failure to remove the old
        // file must never cause the new file to be deleted.
        if (previous is not null)
        {
            try
            {
                await _fileStorage.DeleteAsync(
                    previous.StoredName,
                    CancellationToken.None);
            }
            catch (IOException)
            {
                // The old file can be cleaned up later.
            }
            catch (UnauthorizedAccessException)
            {
                // The new file remains registered and usable.
            }
        }

        return validation;
    }
}
