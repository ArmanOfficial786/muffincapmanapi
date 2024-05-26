namespace MutualFund.Application.Commands.SchemeParameterCommand.CreateSchemeParameter;
public class CreateSchemeParameterCommandValidator : AbstractValidator<CreateSchemeParameterCommand>
{
    public CreateSchemeParameterCommandValidator()
    {
        RuleFor(x => x.ParameterName).MaximumLength(256);
        RuleFor(x => x.ParameterValue).MaximumLength(256);
    }
}
