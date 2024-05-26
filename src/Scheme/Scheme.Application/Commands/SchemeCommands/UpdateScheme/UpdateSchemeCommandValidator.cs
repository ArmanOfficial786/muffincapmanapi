using MutualFund.Application.Commands.SchemeCommands.UpdateScheme;

namespace Security.Application.Commands.SchemeCommands.UpdateScheme;
public class UpdateSchemeCommandValidator : AbstractValidator<UpdateSchemeCommand>
{
    public UpdateSchemeCommandValidator()
    {
        RuleFor(x => x.schemeNameEng).NotEmpty().MaximumLength(256);
        RuleFor(x => x.addressEng1).NotEmpty().MaximumLength(500);
        RuleFor(x => x.addressEng2).NotEmpty().MaximumLength(500);
        RuleFor(x => x.phoneNumberEng).NotEmpty().MaximumLength(20);
        RuleFor(x => x.schemeNameNp).NotEmpty().MaximumLength(500);
        RuleFor(x => x.addressNp1).NotEmpty().MaximumLength(500);
        RuleFor(x => x.addressNp2).NotEmpty().MaximumLength(500);
        RuleFor(x => x.phoneNumberNp).NotEmpty().MaximumLength(20);
        RuleFor(x => x.email).NotEmpty().MaximumLength(20);
        RuleFor(x => x.image).NotEmpty().MaximumLength(500);
    }
}
