using System.ComponentModel.DataAnnotations.Schema;

namespace Workflow.Domain.Entities.Setup;
public class WorkFlowStep : AuditableEntity
{
    public int Order { get; private set; }
    public string Name { get; private set; }
    public bool Terminal { get; private set; } 
    private readonly List<WorkFlowStepAction> _actions= new();
    [NotMapped]
    public IReadOnlyCollection<WorkFlowStepAction> Actions => _actions.AsReadOnly();
    public WorkFlowStep(int order, string name, bool terminal, User? entryBy)
    { 
        Order = order;
        Name = name;
        Terminal = terminal; 
        base.SetEntry(entryBy);
    }
#pragma warning disable CS8618
    private WorkFlowStep() { }

    public void AddAction(WorkFlowStepAction action)
    {
        _actions.Add(action);
    }
}
