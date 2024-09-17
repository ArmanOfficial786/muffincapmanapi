namespace OpenEnd.Domain.Exceptions;
public class InvalidInstallmentException : Exception
{
    public InvalidInstallmentException(Exception? ex = null) : base("Installment is invalid for the SIP", ex)
    {
    }
}
