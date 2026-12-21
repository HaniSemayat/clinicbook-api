namespace ClinicBook.Api.Storage;

public class LocalFileStorage : IFileStorage
{
    private readonly string _rootPath;

    public LocalFileStorage()
    {
        _rootPath = Path.Combine(
            Environment.GetFolderPath(
                Environment.SpecialFolder.LocalApplicationData),
            "ClinicBook",
            "uploads");
    }

    public async Task<string> SaveAsync(
        Stream content,
        string storedName,
        CancellationToken ct)
    {
        var path = GetSafePath(storedName);

        Directory.CreateDirectory(_rootPath);

        try
        {
            await using var destination = new FileStream(
                path,
                FileMode.CreateNew,
                FileAccess.Write,
                FileShare.None,
                bufferSize: 81920,
                options: FileOptions.Asynchronous);

            await content.CopyToAsync(destination, ct);

            return storedName;
        }
        catch
        {
            if (File.Exists(path))
                File.Delete(path);

            throw;
        }
    }

    public Task<Stream?> OpenAsync(
        string storedName,
        CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();

        var path = GetSafePath(storedName);

        if (!File.Exists(path))
            return Task.FromResult<Stream?>(null);

        Stream stream = new FileStream(
            path,
            FileMode.Open,
            FileAccess.Read,
            FileShare.Read,
            bufferSize: 81920,
            options: FileOptions.Asynchronous);

        return Task.FromResult<Stream?>(stream);
    }

    public Task DeleteAsync(
        string storedName,
        CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();

        var path = GetSafePath(storedName);

        if (File.Exists(path))
            File.Delete(path);

        return Task.CompletedTask;
    }

    private string GetSafePath(string storedName)
    {
        if (string.IsNullOrWhiteSpace(storedName) ||
            storedName != Path.GetFileName(storedName))
        {
            throw new ArgumentException("Invalid stored file name.");
        }

        var root = Path.GetFullPath(_rootPath);
        var path = Path.GetFullPath(
            Path.Combine(root, storedName));

        var prefix = root + Path.DirectorySeparatorChar;

        if (!path.StartsWith(
            prefix,
            StringComparison.OrdinalIgnoreCase))
        {
            throw new ArgumentException("Invalid stored file path.");
        }

        return path;
    }
}
