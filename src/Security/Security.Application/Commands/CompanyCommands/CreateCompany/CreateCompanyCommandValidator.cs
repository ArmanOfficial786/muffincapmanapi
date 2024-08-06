namespace Security.Application.Commands.CompanyCommands.CreateCompany;
public class CreateCompanyCommandValidator : AbstractValidator<CreateCompanyCommand>
{
    public CreateCompanyCommandValidator()
    {
        _ = RuleFor(x => x.EngName).NotEmpty().MaximumLength(256);
        _ = RuleFor(x => x.NepName).NotEmpty().MaximumLength(256);
        _ = RuleFor(x => x.EngAddress).NotEmpty().MaximumLength(500);
        _ = RuleFor(x => x.NepAddress).NotEmpty().MaximumLength(500);
        _ = RuleFor(x => x.Phone1).NotEmpty().MaximumLength(20);
        _ = RuleFor(x => x.Phone2).NotEmpty().MaximumLength(20);
        _ = RuleFor(x => x.Email).NotEmpty().EmailAddress();
        _ = RuleFor(x => x.Pan).NotEmpty().Length(9, 9);
        _ = RuleFor(x => x.RegNo).NotEmpty().MaximumLength(20);
        _ = RuleFor(x => x.Url).NotEmpty();
        _ = RuleFor(x => x.MainUserUsername).NotEmpty();
        _ = RuleFor(x => x.MainUserEmail).NotEmpty().EmailAddress();
        _ = RuleFor(x => x.MainUserContact).NotEmpty().MaximumLength(20);
    }
}
