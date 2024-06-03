namespace Workflow.Application.Commands.WorkFlowStepCommands.CreateWorkFlowStep;
public class CreateWorkFlowStepCommand : IRequest<Response<WorkFlowStepViewModel>>
{
    public Guid ModuleId { get; set; }
    public int Order { get; set; }
    public string Name { get; set; }
    public CreateWorkFlowStepCommand(int order, string name)
    {
        Order = order;
        Name = name;
    }
}
