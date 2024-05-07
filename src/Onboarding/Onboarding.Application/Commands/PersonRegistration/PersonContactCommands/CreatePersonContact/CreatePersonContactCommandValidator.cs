namespace Onboarding.Application.Commands.PersonRegistration.PersonContactCommands.CreatePersonContact;
public class CreatePersonContactCommandValidator : AbstractValidator<CreatePersonContactCommand>
{
    public CreatePersonContactCommandValidator()
    {
        //RuleFor(x => x.SubmissionNo).NotNull();
    }
}
public class PersonContactModelValidator : AbstractValidator<PersonContactModel>
{
    public PersonContactModelValidator()
    {
        //RuleFor(x => x.CountryId).NotNull();
        //RuleFor(x => x.SeqNo).NotNull();
        //RuleFor(x => x.ContactType).NotEmpty();
    }
}


