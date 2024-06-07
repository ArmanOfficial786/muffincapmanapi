using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.Application.Common.Exceptions;
public class RequestCreationException : Exception
{
    public RequestCreationException(Exception? ex = null) : base("Unable to create a Request", ex)
    {
    }
}
