namespace ClinicBook.Api.Models;

public class ApplicationUser
{
    public int Id { get; set; }

    public string FullName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string PasswordHash { get; set; } = string.Empty;

    public string Role { get; set; } = "Patient";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
