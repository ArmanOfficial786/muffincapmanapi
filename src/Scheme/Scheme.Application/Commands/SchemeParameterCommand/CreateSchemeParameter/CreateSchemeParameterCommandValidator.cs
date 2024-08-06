namespace MutualFund.Application.Commands.SchemeParameterCommand.CreateSchemeParameter;
public class CreateSchemeParameterCommandValidator : AbstractValidator<CreateSchemeParameterCommand>
{
    public CreateSchemeParameterCommandValidator()
    {
        _ = RuleFor(x => x.ParameterName).MaximumLength(256);
        _ = RuleFor(x => x.ParameterValue).MaximumLength(256);
    }
}
