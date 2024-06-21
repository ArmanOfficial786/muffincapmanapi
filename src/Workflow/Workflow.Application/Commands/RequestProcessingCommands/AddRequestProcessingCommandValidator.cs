namespace Workflow.Application.Commands.RequestProcessingCommands;
public class AddRequestProcessingCommandValidator :AbstractValidator<AddRequestProcessingCommand>
{
    public AddRequestProcessingCommandValidator()
    {
        RuleFor(x => x.ActionId).NotNull();
        RuleFor(x => x.RequestId).NotNull();
        RuleFor(x => x.ForwardUserId).NotNull();
    }
}
