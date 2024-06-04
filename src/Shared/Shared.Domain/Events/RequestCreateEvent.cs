namespace Shared.Domain.Events;
public class RequestCreateEvent : BaseEvent
{
    public Guid RefId { get; private set; }
    public ModuleEnum Application { get; private set; }

    public RequestCreateEvent(Guid refId, string moduleName)
    {
        RefId = refId;
        ModuleName = moduleName;
    }
}
