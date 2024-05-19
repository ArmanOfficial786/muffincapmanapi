namespace Workflow.Application.Commands.WorkFlowStepCommands.CreateWorkFlowStep;
public class CreateWorkFlowStepCommand : IRequest<Response<WorkFlowStepViewModel>>
{
    public Guid ModuleId { get; set; }
    public int Order { get; private set; }
    public string Name { get; private set; }
    public CreateWorkFlowStepCommand(int order, string name)
    {
        Order = order;
        Name = name;
    }
}
