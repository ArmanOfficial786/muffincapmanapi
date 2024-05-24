namespace Workflow.Application.Commands.WorkFlowStepActionCommands.UpdateWorkFlowStepAction;
public class UpdateWorkFlowStepActionCommandValidator : AbstractValidator<UpdateWorkFlowStepActionCommand>
{
    public UpdateWorkFlowStepActionCommandValidator()
    {
        RuleFor(x => x.StepActionId).NotEmpty();
    }

}
