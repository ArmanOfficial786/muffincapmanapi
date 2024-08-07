namespace Shared.Application.Common.Exceptions;
public class RequestCreationException : Exception
{
    public RequestCreationException(Exception? ex = null) : base("Unable to create a Request", ex)
    {
    }
}
