namespace MutualFund.Application.Commands.SchemeChargeCommand.CreateSchemeCharge;

public class CreateSchemeParameterCommandValidator : AbstractValidator<CreateSchemeChargeCommand>
{
    public CreateSchemeParameterCommandValidator()
    {
        RuleFor(x => x.ChargeType).NotEmpty();
        RuleFor(x => x.CalculationMode).NotEmpty();
        RuleFor(x => x.Rate).NotEmpty().GreaterThanOrEqualTo(0);
        RuleFor(x => x.RangeFrom).NotEmpty().GreaterThanOrEqualTo(0);
        RuleFor(x => x.RangeTo).NotEmpty().GreaterThanOrEqualTo(0);
    }
}
