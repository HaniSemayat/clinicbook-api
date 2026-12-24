
namespace ClinicBook.Api.Common;

public static class EastAfricaTime
{
    private static readonly TimeSpan Offset =
        TimeSpan.FromHours(3);

    public static DateTimeOffset Now =>
        DateTimeOffset.UtcNow.ToOffset(Offset);

    public static DateTimeOffset At(
        DateTime date,
        int hour,
        int minute)
    {
        var localTime = DateTime.SpecifyKind(
            date.Date.AddHours(hour).AddMinutes(minute),
            DateTimeKind.Unspecified);

        return new DateTimeOffset(localTime, Offset);
    }
}
