namespace Workflow.Domain.Entities.Setup;
public class StepUser : AuditableEntity
{
    public User User { get; private set; }
    public List<WorkFlowStep> Steps { get; private set; }
    public StepUser(User user, List<WorkFlowStep> steps)
    {
        User = user;
        Steps = steps;
    }
#pragma warning disable CS8618
    private StepUser() { }
}
