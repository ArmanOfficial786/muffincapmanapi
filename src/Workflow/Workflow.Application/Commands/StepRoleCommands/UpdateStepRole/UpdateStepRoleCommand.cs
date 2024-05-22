namespace Workflow.Application.Commands.StepRoleCommands.UpdateStepRole;
public class UpdateStepRoleCommand : IRequest<Response<WorkFlowStepViewModel>>
{
    public Guid StepId { get; set; }
    public Guid StepRoleId { get; set; }
    public Guid RoleId { get; set; }
    public UpdateStepRoleCommand(Guid stepId,Guid stepRoleId, Guid roleId)
    {
        StepId = stepId;
        StepRoleId = stepRoleId;
        RoleId = roleId;
    }
}
