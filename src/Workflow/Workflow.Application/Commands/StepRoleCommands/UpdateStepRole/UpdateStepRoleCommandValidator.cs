namespace Workflow.Application.Commands.StepRoleCommands.UpdateStepRole;
public class UpdateStepRoleCommandValidator : AbstractValidator<UpdateStepRoleCommand>
{
    public UpdateStepRoleCommandValidator()
    {
        RuleFor(x => x.RoleId).NotEmpty();
        RuleFor(x => x.StepRoleId).NotEmpty();
    }

}
