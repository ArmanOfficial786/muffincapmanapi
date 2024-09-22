namespace OpenEnd.Domain.Events;
public class RejectSIPRegistrationEvent : BaseEvent
{
    public Guid CustomerSIPId { get; set; }
    public RejectSIPRegistrationEvent(Guid customerSipId)
    {
        CustomerSIPId = customerSipId;
    }
}
