namespace Onboarding.Domain.Events;
public class TransferKYCEvent : BaseEvent
{
    public Guid UserRegId { get; set; }
    public TransferKYCEvent(Guid userRegId)
    {
        UserRegId = userRegId;
    }
}
