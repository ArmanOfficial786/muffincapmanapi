namespace Workflow.Domain.Entities.Setup;
public class StepRole : AuditableEntity
{
    public Role Role { get; private set; } 
  
    public StepRole(Role role)
    {
        Role = role; 
    }
    public void UpdateRole(Role role)
    {
        Role = role;
    }
#pragma warning disable CS8618

    private StepRole() { }

}
