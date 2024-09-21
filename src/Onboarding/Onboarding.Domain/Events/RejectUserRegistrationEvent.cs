namespace Onboarding.Domain.Events;
public class RejectUserRegistrationEvent : BaseEvent
{
    public Guid UserRegId { get; set; }
    public string? Remarks { get; set; }
    public RejectUserRegistrationEvent(Guid userRegId, string? remarks = null)
    {
        UserRegId = userRegId;
        Remarks = remarks;
    }
}
