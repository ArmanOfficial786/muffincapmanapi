namespace Onboarding.Application.Commands.InstitutionRegistration.InstitutionAddressCommands.CreateInstitutionAddress;
public class CreateInstitutionAddressCommandValidator : AbstractValidator<CreateInstitutionAddressCommand>
{
    public CreateInstitutionAddressCommandValidator()
    {
        RuleFor(x => x.SubmissionNo).NotEmpty();
    }
}

public class InstitutionAddressModelValidator : AbstractValidator<PersonAddressModel>
{
    public InstitutionAddressModelValidator()
    {
        RuleFor(x => x.CountryId).NotNull();
        RuleFor(x => x.StateName).MaximumLength(50);
        RuleFor(x => x.City).MaximumLength(50);
        RuleFor(x => x.AddressLine1).MaximumLength(250);
        RuleFor(x => x.AddressLine2).MaximumLength(250);
    }
}
