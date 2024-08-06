namespace Onboarding.Application.Commands.InstitutionRegistration.InstitutionContactCommands.CreateInstitutionContact;

public class CreateInstitutionContactCommandValidator : AbstractValidator<CreateInstitutionContactCommand>
{
    public CreateInstitutionContactCommandValidator()
    {
        _ = RuleFor(x => x.SubmissionNo).NotNull();
        _ = RuleForEach(x => x.Contacts).NotEmpty();
        _ = RuleForEach(x => x.Contacts).SetValidator(new InstitutionContactModelValidator());
    }
}
public class InstitutionContactModelValidator : AbstractValidator<ContactViewModel>
{
    public InstitutionContactModelValidator()
    {
        _ = RuleFor(x => x.ContactValue).MaximumLength(50);
        _ = RuleFor(x => x.ContactType == ContactType.Phone || x.ContactType == ContactType.Mobile)
           .NotNull()
           .DependentRules(() =>
           {
               _ = RuleFor(x => x.CountryCode).NotEmpty().WithMessage("Country is required!");
           });
    }
}
