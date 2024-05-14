namespace Workflow.Domain.Entities.Setup;
public class StepRole : AuditableEntity
{
    public Role Role { get; private set; }
    public List<WorkFlowStep> Steps { get; private set; }

    public StepRole(Role role, List<WorkFlowStep> steps)
    {
        Role = role;
        Steps = steps;
    }
#pragma warning disable CS8618

    private StepRole() { }

}
