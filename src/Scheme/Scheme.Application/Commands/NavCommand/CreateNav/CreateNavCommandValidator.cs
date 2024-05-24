namespace MutualFund.Application.Commands.NavCommand.CreateNav;
public class CreateNavCommandValidator : AbstractValidator<CreateNavCommand>
{
    public CreateNavCommandValidator()
    {
        RuleFor(x => x.NavValue).NotEmpty();
        RuleFor(x => x.NavDate).NotEmpty();
        RuleFor(x => x.RedemptionComplete).NotEmpty();
        RuleFor(x => x.AllocationComplete).NotEmpty();

    }
}
