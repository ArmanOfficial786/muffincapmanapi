namespace Workflow.Application.Commands.StepUserCommands.CreateStepUser;
public class CreateStepUserCommandValidator : AbstractValidator<CreateStepUserCommand>
{
    public CreateStepUserCommandValidator()
    {
        RuleFor(x => x.UserId).NotEmpty();
    }

}
