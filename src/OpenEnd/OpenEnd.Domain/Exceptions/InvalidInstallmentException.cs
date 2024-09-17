namespace OpenEnd.Domain.Exceptions;
public class InvalidInstallmentException : Exception
{
    public InvalidInstallmentException(Exception? ex = null) : base("Interval is invalid for the SIP", ex)
    {
    }
}
