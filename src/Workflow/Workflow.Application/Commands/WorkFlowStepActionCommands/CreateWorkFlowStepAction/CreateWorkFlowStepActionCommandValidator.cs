namespace Workflow.Application.Commands.WorkFlowStepActionCommands.CreateWorkFlowStepAction;
public class CreateWorkFlowStepActionCommandValidator : AbstractValidator<CreateWorkFlowStepActionCommand>
{
    public CreateWorkFlowStepActionCommandValidator()
    {
        RuleFor(x => x.StepId).NotEmpty();

    }
}
