namespace Workflow.Application.Commands.WorkFlowStepCommands.UpdateWorkFlowStep;
public class UpdateWorkFlowStepCommandValidator : AbstractValidator<UpdateWorkFlowStepCommand>
{
    public UpdateWorkFlowStepCommandValidator()
    {
        _ = RuleFor(x => x.Name).MaximumLength(50);
        _ = RuleFor(x => x.StepId).NotEmpty();
    }
}
