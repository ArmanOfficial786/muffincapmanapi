namespace Onboarding.Application.Commands.InstitutionRegistration.InstitutionContactCommands.CreateInstitutionContact;

public class CreateInstitutionContactCommandValidator : AbstractValidator<CreateInstitutionContactCommand>
{
    public CreateInstitutionContactCommandValidator()
    {
        RuleFor(x => x.SubmissionNo).NotNull();
    }
}
public class InstitutionContactModelValidator : AbstractValidator<ContactViewModel>
{
    public InstitutionContactModelValidator()
    {
        RuleFor(x => x.CountryId).NotNull();
        RuleFor(x => x.ContactValue).MaximumLength(50);
    }
}
