namespace Shared.Application.Common.Exceptions;
public class OTPException : Exception
{
    public OTPException(Exception? ex = null) : base("Unable To send OTP", ex)
    {        
    }

}
