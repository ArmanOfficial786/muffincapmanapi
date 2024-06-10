namespace Shared.Domain.Events;
public class RequestProcessingEvent : BaseEvent
{
    public Guid RequestId { get; private set; }
    public Guid ActionId { get; private set; }
    public Guid? ForwardUserId { get; private set; }
    public string Remarks { get; private set; }

    public RequestProcessingEvent(Guid requestId, Guid actionId, Guid? forwardUserId, string remarks)
    {
        RequestId = requestId;
        ActionId = actionId;
        ForwardUserId = forwardUserId;
        Remarks = remarks;
    }
}
