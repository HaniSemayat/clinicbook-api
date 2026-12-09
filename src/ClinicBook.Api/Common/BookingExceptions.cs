namespace ClinicBook.Api.Common;

public class SlotUnavailableException : Exception
{
    public SlotUnavailableException(string message) : base(message)
    {
    }
}

public class InvalidAppointmentTimeException : Exception
{
    public InvalidAppointmentTimeException(string message) : base(message)
    {
    }
}
