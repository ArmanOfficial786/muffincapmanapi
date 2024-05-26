namespace MutualFund.Application.Commands.SchemeChargeCommand.UpdateSchemeCharge;
public class UpdateSchemeParameterCommandValidator : AbstractValidator<UpdateSchemeChargeCommand>
{
    public UpdateSchemeParameterCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.Rate).NotEmpty().GreaterThanOrEqualTo(0);
        RuleFor(x => x.RangeFrom).NotEmpty().GreaterThanOrEqualTo(0);
        RuleFor(x => x.RangeTo).NotEmpty().GreaterThanOrEqualTo(0);
    }
}

