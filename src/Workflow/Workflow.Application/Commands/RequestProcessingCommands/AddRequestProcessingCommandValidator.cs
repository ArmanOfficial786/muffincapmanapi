namespace Workflow.Application.Commands.RequestProcessingCommands;
public class AddRequestProcessingCommandValidator : AbstractValidator<AddRequestProcessingCommand>
{
    public AddRequestProcessingCommandValidator()
    {
        _ = RuleFor(x => x.ActionId).NotNull();
        _ = RuleFor(x => x.RequestId).NotNull();
    }
}
