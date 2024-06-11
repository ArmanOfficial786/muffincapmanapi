namespace Workflow.Application.Commands.WorkFlowStepCommands.CreateWorkFlowStep;
public class CreateWorkFlowStepCommand : IRequest<Response<WorkFlowStepViewModel>>
{
    public Guid ModuleId { get; set; }
    public int Order { get; set; }
    public string Name { get; set; }
    public bool Initial { get; set; }
    public bool Terminal { get; set; }
    public CreateWorkFlowStepCommand(int order, string name, bool initial, bool terminal)
    {
        Order = order;
        Name = name;
        Initial = initial;
        Terminal = terminal;
    }
}
