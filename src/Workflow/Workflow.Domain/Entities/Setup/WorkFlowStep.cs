namespace Workflow.Domain.Entities.Setup;
public class WorkFlowStep : AuditableEntity
{
    public int Order { get; private set; }
    public string Name { get; private set; }
    public bool Terminal { get; private set; }
    public List<WorkFlowStepAction> Actions { get; private set; }
    public WorkFlowStep(Guid id, int order, string name, bool terminal, List<WorkFlowStepAction> actions)
    {
        Id = id;
        Order = order;
        Name = name;
        Terminal = terminal;
        Actions = actions;
    }
#pragma warning disable CS8618
    private WorkFlowStep() { }

}
