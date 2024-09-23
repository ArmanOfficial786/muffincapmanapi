 namespace OpenEnd.Domain.Events;
public class SIPCancellationEvent : BaseEvent
{
    public Guid CustomerSIPId { get; set; }
    public SIPCancellationEvent(Guid customerSIPId)
    {
        CustomerSIPId = customerSIPId;
    }
}
