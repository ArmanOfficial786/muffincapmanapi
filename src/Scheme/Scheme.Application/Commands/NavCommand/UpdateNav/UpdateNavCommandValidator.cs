namespace MutualFund.Application.Commands.NavCommand.UpdateNav;
internal class UpdateNavCommandValidator : AbstractValidator<UpdateNavCommand>
{
    public UpdateNavCommandValidator()
    {
        _ = RuleFor(x => x.Id).NotEmpty();
        _ = RuleFor(x => x.NavValue).NotEmpty();
        _ = RuleFor(x => x.NavDate).NotEmpty();
        _ = RuleFor(x => x.RedemptionComplete).NotEmpty();
        _ = RuleFor(x => x.AllocationComplete).NotEmpty();

    }
}
