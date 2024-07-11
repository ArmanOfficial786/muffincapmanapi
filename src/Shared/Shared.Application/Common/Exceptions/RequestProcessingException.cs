namespace Shared.Application.Common.Exceptions;
public class RequestProcessingException : Exception
{
    public RequestProcessingException(string message) : base(message)
    { }
    public RequestProcessingException(Exception? ex = null) : base("Unable to create Request Processing", ex)
    { }
}
