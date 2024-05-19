
namespace Workflow.Domain.Entities.Setup;
public class WorkFlowStepAction : AuditableEntity
{
    public string Name { get; private set; }

    public bool HasRemarks { get; private set; }
    public bool HasDocument { get; private set; }
    public WorkFlowStep NextStep { get; private set; }

    public ActionType ActionType { get; private set; }

    public WorkFlowStepAction(
        string name,
        bool hasRemarks,
        bool hasdocument,
        WorkFlowStep nextStep,
        ActionType actionType,
        User? entryBy)
    {
        Name = name;
        HasRemarks = hasRemarks;
        HasDocument = hasdocument;
        NextStep = nextStep;
        ActionType = actionType;
        base.SetEntry(entryBy);
    }
#pragma warning disable CS8618
    private WorkFlowStepAction() { }
}
