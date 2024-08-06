namespace Onboarding.Application.Commands.PersonRegistration.PersonContactCommands.CreatePersonContact;
public class CreatePersonContactCommandValidator : AbstractValidator<CreatePersonContactCommand>
{
    public CreatePersonContactCommandValidator()
    {
        _ = RuleFor(x => x.SubmissionNo).NotNull().NotEmpty();
        _ = RuleFor(x => x.Contacts).NotEmpty();
        _ = RuleForEach(x => x.Contacts).SetValidator(new PersonContactModelValidator());
    }
}
public class PersonContactModelValidator : AbstractValidator<PersonContactModel>
{
    public PersonContactModelValidator()
    {
        _ = RuleFor(x => x.ContactValue).MaximumLength(50);
        _ = RuleFor(x => x.ContactType == ContactType.Phone || x.ContactType == ContactType.Mobile)
            .NotNull()
            .DependentRules(() =>
        {
            _ = RuleFor(x => x.CountryCode).NotEmpty().WithMessage("Country is required!");
        });
        _ = RuleFor(x => x.ContactValue).EmailAddress().When(x => x.ContactType == ContactType.Email);
    }
}


