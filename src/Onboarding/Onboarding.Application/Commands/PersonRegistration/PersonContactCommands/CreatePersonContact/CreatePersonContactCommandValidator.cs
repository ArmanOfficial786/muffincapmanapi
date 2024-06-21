namespace Onboarding.Application.Commands.PersonRegistration.PersonContactCommands.CreatePersonContact;
public class CreatePersonContactCommandValidator : AbstractValidator<CreatePersonContactCommand>
{
    public CreatePersonContactCommandValidator()
    {
        RuleFor(x => x.SubmissionNo).NotNull().NotEmpty();
        RuleFor(x => x.Contacts).NotEmpty();
        RuleForEach(x => x.Contacts).SetValidator(new PersonContactModelValidator());
    }
}
public class PersonContactModelValidator : AbstractValidator<PersonContactModel>
{
    public PersonContactModelValidator()
    {
        RuleFor(x => x.ContactValue).MaximumLength(50);
        RuleFor(x => x.ContactType == ContactType.Phone || x.ContactType == ContactType.Mobile)
            .NotNull()
            .DependentRules(() =>
        {
            RuleFor(x => x.CountryCode).NotEmpty().WithMessage("Country is required!");
        });
        RuleFor(x => x.ContactValue).EmailAddress().When(x => x.ContactType == ContactType.Email);
    }
}


