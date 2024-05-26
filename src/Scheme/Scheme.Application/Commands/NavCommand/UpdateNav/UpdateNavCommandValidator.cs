namespace MutualFund.Application.Commands.NavCommand.UpdateNav;
internal class UpdateNavCommandValidator : AbstractValidator<UpdateNavCommand>
{
    public UpdateNavCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.NavValue).NotEmpty();
        RuleFor(x => x.NavDate).NotEmpty();
        RuleFor(x => x.RedemptionComplete).NotEmpty();
        RuleFor(x => x.AllocationComplete).NotEmpty();

    }
}
