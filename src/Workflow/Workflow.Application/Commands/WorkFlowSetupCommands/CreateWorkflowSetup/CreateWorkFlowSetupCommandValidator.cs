namespace Workflow.Application.Commands.WorkFlowSetupCommands.CreateWorkflowSetup;
public class CreateWorkFlowSetupCommandValidator : AbstractValidator<CreateWorkFlowSetupCommand>
{
    public CreateWorkFlowSetupCommandValidator()
    {
        RuleFor(x => x.ModuleId)
            .NotNull();
    }
}
