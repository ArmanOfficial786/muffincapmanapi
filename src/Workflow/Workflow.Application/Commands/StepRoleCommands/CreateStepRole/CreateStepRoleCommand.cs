namespace Workflow.Application.Commands.StepRoleCommands.CreateStepRole;
public record CreateStepRoleCommand : IRequest<Response<WorkFlowStepViewModel>>
{
    public Guid StepId { get; set; }
    public Guid RoleId { get; set; }
    public CreateStepRoleCommand(Guid stepId, Guid roleId)
    {
        StepId = stepId;
        RoleId = roleId;
    }
}

