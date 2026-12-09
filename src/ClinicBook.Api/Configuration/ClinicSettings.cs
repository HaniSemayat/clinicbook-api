namespace ClinicBook.Api.Configuration;

public class ClinicSettings
{
    public string Name { get; set; } = string.Empty;

    public string Currency { get; set; } = string.Empty;

    public int AppointmentDurationMinutes { get; set; }

    public string OpeningTime { get; set; } = string.Empty;

    public string ClosingTime { get; set; } = string.Empty;

    public string[] WorkingDays { get; set; } = [];
}
