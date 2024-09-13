namespace MutualFund.Application.Commands.NavCommand.CreateNav;
public class CreateNavCommandValidator : AbstractValidator<CreateNavCommand>
{
    public CreateNavCommandValidator()
    {
        _ = RuleFor(x => x.NavValue).NotEmpty();
        _ = RuleFor(x => x.NavDate).NotEmpty();
        _ = RuleFor(x => x.RedemptionComplete).NotEmpty();
        _ = RuleFor(x => x.AllocationComplete).NotEmpty();

    }
}
