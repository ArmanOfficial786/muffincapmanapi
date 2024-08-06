namespace MutualFund.Application.Commands.SchemeChargeCommand.CreateSchemeCharge;

public class CreateSchemeChargeCommandValidator : AbstractValidator<CreateSchemeChargeCommand>
{
    public CreateSchemeChargeCommandValidator()
    {

        _ = RuleFor(x => x.Rate).NotEmpty().GreaterThanOrEqualTo(0);
        _ = RuleFor(x => x.RangeFrom).NotEmpty().GreaterThanOrEqualTo(0);
        _ = RuleFor(x => x.RangeTo).NotEmpty().GreaterThanOrEqualTo(0);
    }
}
