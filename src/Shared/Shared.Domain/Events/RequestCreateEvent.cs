namespace Shared.Domain.Events;
public class RequestCreateEvent : BaseEvent
{
    public Guid RefId { get; private set; }
    public ModuleEnum Module { get; private set; }
    [MaxLength(100)]
    public long SubmissionNo { get; private set; }
    public string Remarks { get; private set; }

    public RequestCreateEvent(ModuleEnum module, Guid refId, string remarks)
    {
        Module = module;
        RefId = refId;
        Remarks = remarks;
    }
}
