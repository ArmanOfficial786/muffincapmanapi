using MutualFund.Application.Commands.SchemeParameterCommand.UpdateSchemeParameter;
namespace MutualFund.Application.Commands.SchemeChargeParameter.UpdateSchemeParameter;
public class UpdateSchemeParameterCommandValidator : AbstractValidator<UpdateSchemeParameterCommand>
{
    public UpdateSchemeParameterCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.ParameterName).MaximumLength(256);
        RuleFor(x => x.ParameterValue).MaximumLength(256);

    }
}

