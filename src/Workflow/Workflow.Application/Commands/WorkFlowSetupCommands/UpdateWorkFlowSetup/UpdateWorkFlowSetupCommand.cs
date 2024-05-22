namespace Workflow.Application.Commands.WorkFlowSetupCommands.UpdateWorkFlowSetup;
public class UpdateWorkFlowSetupCommand: IRequest<Response<WorkFlowSetupViewModel>>
{
    public Guid Id { get; set; }
    public Guid ModuleId { get; set; }

    public UpdateWorkFlowSetupCommand(Guid id, Guid moduleId)
    {
        Id = id;
        ModuleId = moduleId;
    }

}
