namespace Workflow.Application.Commands.WorkFlowStepCommands.UpdateWorkFlowStep;
public record UpdateWorkFlowStepCommand : IRequest<Response<WorkFlowStepViewModel>>
{
    public Guid StepId { get; set; }
    public int Order { get; set; }
    public string Name { get; set; }
    public bool Initial { get; set; }
    public bool Terminal { get; set; }
    public UpdateWorkFlowStepCommand(int order, string name, bool initial, bool terminal)
    {
        Order = order;
        Name = name;
        Initial = initial;
        Terminal = terminal;
    }
}
