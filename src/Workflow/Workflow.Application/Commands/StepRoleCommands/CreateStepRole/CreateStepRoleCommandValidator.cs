namespace Workflow.Application.Commands.StepRoleCommands.CreateStepRole;
public class CreateStepRoleCommandValidator : AbstractValidator<CreateStepRoleCommand>
{
    public CreateStepRoleCommandValidator()
    {
        RuleFor(x => x.RoleId).NotEmpty();
        RuleFor(x => x.StepId).NotEmpty();
    }

}
