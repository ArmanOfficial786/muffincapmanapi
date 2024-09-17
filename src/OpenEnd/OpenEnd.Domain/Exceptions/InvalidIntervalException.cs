namespace OpenEnd.Domain.Exceptions;
public class InvalidIntervalException : Exception
{
    public InvalidIntervalException(Exception? ex = null) : base("Interval is invalid for the SIP", ex)
    {
    }
}
