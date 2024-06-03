namespace Onboarding.Application.Commands.InstitutionRegistration.InstitutionContactCommands.CreateInstitutionContact;

public class CreateInstitutionContactCommandValidator : AbstractValidator<CreateInstitutionContactCommand>
{
    public CreateInstitutionContactCommandValidator()
    {
        RuleFor(x => x.SubmissionNo).NotNull();
        RuleForEach(x => x.Contacts).NotEmpty();
        RuleForEach(x => x.Contacts).SetValidator(new InstitutionContactModelValidator());
    }
}
public class InstitutionContactModelValidator : AbstractValidator<ContactViewModel>
{
    public InstitutionContactModelValidator()
    {
        RuleFor(x => x.ContactValue).MaximumLength(50);
        RuleFor(x => x.ContactType == ContactType.Phone || x.ContactType == ContactType.Mobile)
           .NotNull()
           .DependentRules(() =>
           {
               RuleFor(x => x.CountryCode).NotEmpty().WithMessage("Country is required!");
           });
    }
}
