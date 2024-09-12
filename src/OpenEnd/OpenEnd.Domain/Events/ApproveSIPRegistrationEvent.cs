namespace OpenEnd.Domain.Events;
public class ApproveSIPRegistrationEvent : BaseEvent
{
    public Guid CustomerSIPId { get; set; }
    public ApproveSIPRegistrationEvent(Guid customerSipId)
    {
        CustomerSIPId = customerSipId;
    }
}
