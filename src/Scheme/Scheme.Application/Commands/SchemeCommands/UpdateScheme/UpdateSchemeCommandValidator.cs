namespace MutualFund.Application.Commands.SchemeCommands.UpdateScheme;
public class UpdateSchemeCommandValidator : AbstractValidator<UpdateSchemeCommand>
{
    public UpdateSchemeCommandValidator()
    {
        _ = RuleFor(x => x.schemeNameEng).NotEmpty().MaximumLength(256);
        _ = RuleFor(x => x.addressEng1).NotEmpty().MaximumLength(500);
        _ = RuleFor(x => x.addressEng2).NotEmpty().MaximumLength(500);
        _ = RuleFor(x => x.phoneNumberEng).NotEmpty().MaximumLength(20);
        _ = RuleFor(x => x.schemeNameNp).NotEmpty().MaximumLength(256);
        _ = RuleFor(x => x.addressNp1).NotEmpty().MaximumLength(500);
        _ = RuleFor(x => x.addressNp2).NotEmpty().MaximumLength(500);
        _ = RuleFor(x => x.phoneNumberNp).NotEmpty().MaximumLength(20);
        _ = RuleFor(x => x.email).NotEmpty().MaximumLength(256);
        _ = RuleFor(x => x.image).NotEmpty().MaximumLength(500);
    }
}
