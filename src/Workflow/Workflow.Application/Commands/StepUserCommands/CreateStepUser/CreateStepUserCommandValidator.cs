namespace Workflow.Application.Commands.StepUserCommands.CreateStepUser;
public class CreateStepUserCommandValidator : AbstractValidator<CreateStepUserCommand>
{
    public CreateStepUserCommandValidator()
    {
        _ = RuleFor(x => x.StepId).NotEmpty();
        _ = RuleFor(x => x.UserId).NotEmpty();
    }

}
