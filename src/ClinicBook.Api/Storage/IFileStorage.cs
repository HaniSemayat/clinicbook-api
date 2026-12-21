namespace ClinicBook.Api.Storage;

public interface IFileStorage
{
    Task<string> SaveAsync(
        Stream content,
        string storedName,
        CancellationToken ct);

    Task<Stream?> OpenAsync(
        string storedName,
        CancellationToken ct);

    Task DeleteAsync(
        string storedName,
        CancellationToken ct);
}
