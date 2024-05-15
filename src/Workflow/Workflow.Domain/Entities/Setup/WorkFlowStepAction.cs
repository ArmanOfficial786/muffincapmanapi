
namespace Workflow.Domain.Entities.Setup;
public class WorkFlowStepAction : AuditableEntity
{
    public string Name { get; private set; }

    public bool HasRemarks { get; private set; }
    public bool HasDocument { get; private set; }
    public WorkFlowStep NextStep { get; private set; }

    public ActionType ActionType { get; private set; }

    public WorkFlowStepAction(Guid id, string name, WorkFlowStep nextStep)
    {
        Id = id;
        Name = name;
        NextStep = nextStep;
    }
#pragma warning disable CS8618
    private WorkFlowStepAction() { }
}
