namespace Workflow.Domain.Entities.Setup;
public class StepUser : AuditableEntity
{
    public WorkFlowStep Step { get; private set; }
    public User User { get; private set; }
    public StepUser(WorkFlowStep step, User user)
    {
        Step = step;
        User = user;
    }
    public void UpdateUser(User user)
    {
        User = user;
    }
#pragma warning disable CS8618
    private StepUser() { }
}
