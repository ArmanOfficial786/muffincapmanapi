namespace Workflow.Application.Commands.StepUserCommands.UpdateStepUser;
public class UpdateStepUserCommandValidator : AbstractValidator<UpdateStepUserCommand>
{
    public UpdateStepUserCommandValidator()
    {
        RuleFor(x => x.UserId).NotEmpty();
        RuleFor(x => x.StepUserId).NotEmpty();
    }
}
