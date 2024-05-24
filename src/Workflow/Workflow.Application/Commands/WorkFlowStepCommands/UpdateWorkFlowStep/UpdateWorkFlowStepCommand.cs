namespace Workflow.Application.Commands.WorkFlowStepCommands.UpdateWorkFlowStep;
public record UpdateWorkFlowStepCommand : IRequest<Response<WorkFlowStepViewModel>>
{
    public Guid StepId { get; set; }
    public int Order { get; set; }
    public string Name { get; set; }
    public UpdateWorkFlowStepCommand(int order, string name)
    {
        Order = order;
        Name = name;
    }
}
