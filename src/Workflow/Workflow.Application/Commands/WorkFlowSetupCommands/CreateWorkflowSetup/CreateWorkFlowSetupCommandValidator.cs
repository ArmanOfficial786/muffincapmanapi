namespace Workflow.Application.Commands.WorkFlowSetupCommands.CreateWorkflowSetup;
public class CreateWorkFlowSetupCommandValidator : AbstractValidator<CreateWorkFlowSetupCommand>
{
    public CreateWorkFlowSetupCommandValidator()
    {
        _ = RuleFor(x => x.ModuleId)
            .NotNull();
    }
}
