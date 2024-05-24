namespace Workflow.Application.Commands.StepRoleCommands.UpdateStepRole;
public class UpdateStepRoleCommand : IRequest<Response<StepRoleViewModel>>
{
    public Guid StepRoleId { get; set; }
    public Guid RoleId { get; set; }
    public UpdateStepRoleCommand(Guid stepRoleId, Guid roleId)
    {
        StepRoleId = stepRoleId;
        RoleId = roleId;
    }
}
