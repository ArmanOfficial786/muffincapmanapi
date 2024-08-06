namespace Workflow.Application.Commands.WorkFlowStepActionCommands.UpdateWorkFlowStepAction;
public class UpdateWorkFlowStepActionCommandValidator : AbstractValidator<UpdateWorkFlowStepActionCommand>
{
    public UpdateWorkFlowStepActionCommandValidator()
    {
        _ = RuleFor(x => x.StepActionId).NotEmpty();
    }

}
