namespace Security.Application.Commands.CompanyCommands.CreateCompany;
public class CreateCompanyCommandValidator : AbstractValidator<CreateCompanyCommand>
{
    public CreateCompanyCommandValidator()
    {
        RuleFor(x => x.EngName).NotEmpty().MaximumLength(256);
        RuleFor(x => x.NepName).NotEmpty().MaximumLength(256);
        RuleFor(x => x.EngAddress).NotEmpty().MaximumLength(500);
        RuleFor(x => x.NepAddress).NotEmpty().MaximumLength(500);
        RuleFor(x => x.Phone1).NotEmpty().MaximumLength(20);
        RuleFor(x => x.Phone2).NotEmpty().MaximumLength(20);
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.Pan).NotEmpty().Length(9, 9);
        RuleFor(x => x.RegNo).NotEmpty().MaximumLength(20);
        RuleFor(x => x.Url).NotEmpty();
        RuleFor(x => x.MainUserUsername).NotEmpty();
        RuleFor(x => x.MainUserEmail).NotEmpty().EmailAddress();
        RuleFor(x => x.MainUserContact).NotEmpty().MaximumLength(20);
    }
}
