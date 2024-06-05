namespace Workflow.Application.Commands.WorkFlowStepCommands.UpdateWorkFlowStep;
public class UpdateWorkFlowStepCommandValidator : AbstractValidator<UpdateWorkFlowStepCommand>
{
    public UpdateWorkFlowStepCommandValidator()
    {
        RuleFor(x => x.Name).MaximumLength(50);
        RuleFor(x => x.StepId).NotEmpty();
    }
}
