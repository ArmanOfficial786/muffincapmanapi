namespace MutualFund.Application.Commands.SchemeChargeCommand.UpdateSchemeCharge;
public class UpdateSchemeChargeCommandValidator : AbstractValidator<UpdateSchemeChargeCommand>
{
    public UpdateSchemeChargeCommandValidator()
    {
        _ = RuleFor(x => x.Id).NotEmpty();
        _ = RuleFor(x => x.Rate).NotEmpty().GreaterThanOrEqualTo(0);
        _ = RuleFor(x => x.RangeFrom).NotEmpty().GreaterThanOrEqualTo(0);
        _ = RuleFor(x => x.RangeTo).NotEmpty().GreaterThanOrEqualTo(0);
    }
}

