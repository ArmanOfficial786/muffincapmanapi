namespace OpenEnd.Domain.Events;
public class ApproveSIInstallmentEvent : BaseEvent
{
    public Guid SIPInstallmentId { get; set; }
    public ApproveSIInstallmentEvent(Guid sIPInstallmentId)
    {
        SIPInstallmentId = sIPInstallmentId;
    }
}
