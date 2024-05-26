namespace Workflow.Application.Commands.WorkFlowStepActionCommands.UpdateWorkFlowStepAction;
public class UpdateWorkFlowStepActionCommand : IRequest<Response<WorkFlowStepActionViewModel>>
{
    public Guid StepActionId { get; set; }
    public string Name { get; set; }
    public bool HasRemarks { get; set; }
    public bool HasDocument { get; set; }
    public Guid NextStep { get; set; }
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public ActionType ActionType { get; set; }
    public UpdateWorkFlowStepActionCommand(
        string name,
        bool hasRemarks,
        bool hasDocument,
        Guid nextStep,
        ActionType actionType)
    {
        Name = name;
        HasRemarks = hasRemarks;
        HasDocument = hasDocument;
        NextStep = nextStep;
        ActionType = actionType;
    }
}
