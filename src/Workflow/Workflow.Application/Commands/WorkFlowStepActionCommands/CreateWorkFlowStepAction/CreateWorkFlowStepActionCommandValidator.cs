namespace Workflow.Application.Commands.WorkFlowStepActionCommands.CreateWorkFlowStepAction;
public class CreateWorkFlowStepActionCommandValidator : AbstractValidator<CreateWorkFlowStepActionCommand>
{
    public CreateWorkFlowStepActionCommandValidator()
    {
        _ = RuleFor(x => x.StepId).NotEmpty();
        _ = RuleFor(x => x.Name).MaximumLength(50);
    }
}
