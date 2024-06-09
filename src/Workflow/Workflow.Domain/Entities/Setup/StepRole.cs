namespace Workflow.Domain.Entities.Setup;
public class StepRole : AuditableEntity
{
    public WorkFlowStep Step { get; private set; }
    public Role Role { get; private set; } 
    public StepRole(WorkFlowStep step, Role role)
    {
        Step = step;
        Role = role; 
    }
    public void UpdateRole(Role role)
    {
        Role = role;
    }
#pragma warning disable CS8618

    private StepRole() { }

}
