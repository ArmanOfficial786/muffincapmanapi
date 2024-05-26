namespace Workflow.Domain.Entities.Setup;
public class StepUser : AuditableEntity
{
    public User User { get; set; }
    public StepUser(User user)
    {
        User = user; 
    }
    public void UpdateUser(User user)
    {
        User = user;
    }
#pragma warning disable CS8618
    private StepUser() { }
}
