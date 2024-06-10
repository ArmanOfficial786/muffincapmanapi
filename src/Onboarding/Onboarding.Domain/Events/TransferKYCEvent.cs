namespace Onboarding.Domain.Events;
public class TransferKYCEvent : BaseEvent
{
    public Guid userRegId { get; set; }
    public TransferKYCEvent(Guid userRegId)
    {
        this.userRegId = userRegId;
    }
}
