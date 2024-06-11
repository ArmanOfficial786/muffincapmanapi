namespace Workflow.Application.Commands.WorkFlowStepActionCommands.CreateWorkFlowStepAction;
public record CreateWorkFlowStepActionCommand : IRequest<Response<WorkFlowStepActionViewModel>>
{
    public Guid StepId { get; set; }

    public string Name { get; set; }

    public bool HasRemarks { get; set; }
    public bool HasDocument { get; set; }
    public Guid NextStep { get; set; }
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public ActionType ActionType { get; set; }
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
