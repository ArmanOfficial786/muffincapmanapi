namespace Shared.Application.Common.Exceptions;
public class RequestProcessingException : Exception
{
    public RequestProcessingException(Exception? ex = null) : base("Unable to create Request Processing", ex)
    { }
}
