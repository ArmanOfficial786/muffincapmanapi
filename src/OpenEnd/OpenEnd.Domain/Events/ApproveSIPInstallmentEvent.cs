namespace OpenEnd.Domain.Events;
public class ApproveSIPInstallmentEvent : BaseEvent
{
    public Guid SIPInstallmentId { get; set; }
    public ApproveSIPInstallmentEvent(Guid sIPInstallmentId)
    {
        SIPInstallmentId = sIPInstallmentId;
    }
}
