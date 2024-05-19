namespace Workflow.Application.Commands.WorkFlowSetupCommands.CreateWorkflowSetup;

public class CreateWorkFlowSetupCommand: IRequest<Response<WorkFlowSetupViewModel>>
{ 
    public Guid ModuleId { get; set; }     

    public CreateWorkFlowSetupCommand(Guid moduleId)
    {
        ModuleId = moduleId; 
    }

}
