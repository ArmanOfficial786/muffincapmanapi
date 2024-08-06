namespace Workflow.Application.Commands.StepRoleCommands.CreateStepRole;
public class CreateStepRoleCommandValidator : AbstractValidator<CreateStepRoleCommand>
{
    public CreateStepRoleCommandValidator()
    {
        _ = RuleFor(x => x.RoleId).NotEmpty();
        _ = RuleFor(x => x.StepId).NotEmpty();
    }

}
