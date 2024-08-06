namespace Workflow.Application.Commands.StepUserCommands.UpdateStepUser;
public class UpdateStepUserCommandValidator : AbstractValidator<UpdateStepUserCommand>
{
    public UpdateStepUserCommandValidator()
    {
        _ = RuleFor(x => x.UserId).NotEmpty();
        _ = RuleFor(x => x.StepUserId).NotEmpty();
    }
}
