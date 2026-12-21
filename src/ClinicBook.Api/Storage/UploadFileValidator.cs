using Microsoft.AspNetCore.Http;

namespace ClinicBook.Api.Storage;

public record UploadValidationResult(
    bool IsValid,
    string? ErrorCode = null,
    string? ErrorMessage = null,
    string? Extension = null,
    string? ContentType = null);

public static class UploadFileValidator
{
    public const long MaxFileSize = 5 * 1024 * 1024;
    public const long MaxRequestSize = MaxFileSize + (64 * 1024);

    private static readonly Dictionary<string, string> AllowedTypes =
        new(StringComparer.OrdinalIgnoreCase)
        {
            [".jpg"] = "image/jpeg",
            [".jpeg"] = "image/jpeg",
            [".png"] = "image/png",
            [".webp"] = "image/webp"
        };

    public static async Task<UploadValidationResult> ValidateAsync(
        IFormFile file,
        CancellationToken ct)
    {
        if (file.Length == 0)
            return Fail("FILE_EMPTY", "The uploaded file is empty.");

        if (file.Length > MaxFileSize)
            return Fail("FILE_TOO_LARGE", "Maximum file size is 5 MB.");

        var extension = Path.GetExtension(file.FileName)
            .ToLowerInvariant();

        if (!AllowedTypes.TryGetValue(extension, out var expectedType))
        {
            return Fail(
                "FILE_TYPE_NOT_ALLOWED",
                "Only JPEG, PNG and WebP images are accepted.");
        }

        if (!string.Equals(
            file.ContentType,
            expectedType,
            StringComparison.OrdinalIgnoreCase))
        {
            return Fail(
                "FILE_CONTENT_TYPE_MISMATCH",
                "The declared content type does not match the file extension.");
        }

        await using var stream = file.OpenReadStream();

        var header = new byte[12];
        var totalRead = 0;

        while (totalRead < header.Length)
        {
            var read = await stream.ReadAsync(
                header.AsMemory(totalRead, header.Length - totalRead),
                ct);

            if (read == 0)
                break;

            totalRead += read;
        }

        stream.Position = 0;

        if (!HasValidSignature(extension, header, totalRead))
        {
            return Fail(
                "FILE_SIGNATURE_INVALID",
                "The file contents do not match an accepted image format.");
        }

        return new UploadValidationResult(
            true,
            Extension: extension,
            ContentType: expectedType);
    }

    private static bool HasValidSignature(
        string extension,
        byte[] header,
        int length)
    {
        return extension switch
        {
            ".jpg" or ".jpeg" =>
                length >= 3 &&
                header[0] == 0xFF &&
                header[1] == 0xD8 &&
                header[2] == 0xFF,

            ".png" =>
                length >= 8 &&
                header.Take(8).SequenceEqual(
                    new byte[]
                    {
                        0x89, 0x50, 0x4E, 0x47,
                        0x0D, 0x0A, 0x1A, 0x0A
                    }),

            ".webp" =>
                length >= 12 &&
                header.Take(4).SequenceEqual(
                    new byte[] { 0x52, 0x49, 0x46, 0x46 }) &&
                header.Skip(8).Take(4).SequenceEqual(
                    new byte[] { 0x57, 0x45, 0x42, 0x50 }),

            _ => false
        };
    }

    private static UploadValidationResult Fail(
        string code,
        string message)
    {
        return new UploadValidationResult(
            false,
            code,
            message);
    }
}

