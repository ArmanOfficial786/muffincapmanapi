namespace Workflow.Application.Commands.WorkFlowStepCommands.CreateWorkFlowStep;
public class CreateWorkFlowStepCommandValidator : AbstractValidator<CreateWorkFlowStepCommand>
{
    public CreateWorkFlowStepCommandValidator()
    {
        _ = RuleFor(x => x.Name).MaximumLength(50);
        _ = RuleFor(x => x.ModuleId).NotEmpty();
    }
}
