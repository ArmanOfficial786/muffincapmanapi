using System.ComponentModel.DataAnnotations;

namespace Workflow.Domain.Entities.Setup;
public class WorkFlowStepAction : AuditableEntity
{
    [MaxLength(100)]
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
        ActionType actionType)
    {
        Name = name;
        HasRemarks = hasRemarks;
        HasDocument = hasdocument;
        NextStep = nextStep;
        ActionType = actionType;
    }
#pragma warning disable CS8618
    private WorkFlowStepAction() { }

    public void UpdateStepAction(
        string name,
        bool hasRemarks,
        bool hasdocument,
        WorkFlowStep nextStep,
        ActionType actionType)
    {
        Name = name;
        HasRemarks = hasRemarks;
        HasDocument = hasdocument;
        NextStep = nextStep;
        ActionType = actionType;
    }
}
