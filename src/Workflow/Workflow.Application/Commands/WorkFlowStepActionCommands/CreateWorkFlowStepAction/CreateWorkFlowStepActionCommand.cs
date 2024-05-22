namespace Workflow.Application.Commands.WorkFlowStepActionCommands.CreateWorkFlowStepAction;
public record CreateWorkFlowStepActionCommand : IRequest<Response<WorkFlowStepViewModel>>
{
    public Guid StepId { get; set; }

    public string Name { get; private set; }

    public bool HasRemarks { get; private set; }
    public bool HasDocument { get; private set; }
    public Guid NextStep { get; private set; }
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public ActionType ActionType { get; private set; }
    public CreateWorkFlowStepActionCommand(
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
