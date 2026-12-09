namespace ClinicBook.Api.Common;

public class CancellationWindowClosedException : Exception
{
    public CancellationWindowClosedException(string message) : base(message)
    {
    }
}
