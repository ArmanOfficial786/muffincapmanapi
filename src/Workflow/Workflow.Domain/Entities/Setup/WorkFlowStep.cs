using System.ComponentModel.DataAnnotations;

namespace Workflow.Domain.Entities.Setup;
public class WorkFlowStep : AuditableEntity
{
    public int Order { get; private set; }
    [MaxLength(100)]
    public string Name { get; private set; }
    public bool Initial { get; private set; } 
    public bool Terminal { get; private set; } 
    private readonly List<WorkFlowStepAction> _actions= new(); 
    public IReadOnlyCollection<WorkFlowStepAction> Actions => _actions.AsReadOnly();

    private readonly List<StepUser> _users = new();
    public IReadOnlyCollection<StepUser> Users => _users.AsReadOnly();
    private readonly List<StepRole> _roles = new();
    public IReadOnlyCollection<StepRole> Roles => _roles.AsReadOnly();


    public WorkFlowStep(int order, string name, bool initial, bool terminal)
    { 
        Order = order;
        Name = name;
        Initial = initial;
        Terminal = terminal; 
    }

    public void UpdateStep(int order, string name, bool initial, bool terminal)
    {
        Order = order;
        Name = name;
        Initial = initial;
        Terminal = terminal;
    }
#pragma warning disable CS8618
    private WorkFlowStep() { }

    public void AddAction(WorkFlowStepAction action)
    {
        _actions.Add(action);
    }

    public void AddUser(StepUser user)
    {
        _users.Add(user);
    }
     public void AddRole(StepRole role)
    {
        _roles.Add(role);
    }
    

}
