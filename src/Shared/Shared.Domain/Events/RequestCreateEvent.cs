using Security.Domain.Enums;

namespace Shared.Domain.Events;
public class RequestCreateEvent : BaseEvent
{
    public Guid RefId { get; private set; }
    public VerificationModule Module { get; private set; }

    public RequestCreateEvent(VerificationModule module, Guid refId)
    {
        Module = module;
        RefId = refId;
    }
}
