namespace Workflow.Application.Commands.StepRoleCommands.UpdateStepRole;
public class UpdateStepRoleCommandValidator : AbstractValidator<UpdateStepRoleCommand>
{
    public UpdateStepRoleCommandValidator()
    {
        _ = RuleFor(x => x.RoleId).NotEmpty();
        _ = RuleFor(x => x.StepRoleId).NotEmpty();
    }

}
