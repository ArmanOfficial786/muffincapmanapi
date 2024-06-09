namespace Workflow.Application.Commands.WorkFlowStepCommands.CreateWorkFlowStep;
public class CreateWorkFlowStepCommandValidator : AbstractValidator<CreateWorkFlowStepCommand>
{
    public CreateWorkFlowStepCommandValidator()
    {
        RuleFor(x => x.Name).MaximumLength(50);
        RuleFor(x => x.ModuleId).NotEmpty();
    }
}
