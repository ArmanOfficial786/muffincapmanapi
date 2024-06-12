using Security.Domain.Enums;

namespace Shared.Domain.Events;
public class RequestCreateEvent : BaseEvent
{
    public Guid RefId { get; private set; }
    public ModuleEnum Module { get; private set; }

    public RequestCreateEvent(ModuleEnum module, Guid refId)
    {
        Module = module;
        RefId = refId;
    }
}
