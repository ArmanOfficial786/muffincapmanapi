namespace MutualFund.Application.Commands.SchemeParameterCommand.UpdateSchemeParameter;
public class UpdateSchemeParameterCommandValidator : AbstractValidator<UpdateSchemeParameterCommand>
{
    public UpdateSchemeParameterCommandValidator()
    {
        _ = RuleFor(x => x.Id).NotEmpty();
        _ = RuleFor(x => x.ParameterName).MaximumLength(256);
        _ = RuleFor(x => x.ParameterValue).MaximumLength(256);

    }
}

