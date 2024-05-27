namespace Onboarding.Application.Commands.PersonRegistration.PersonContactCommands.UpdatePersonContact;
internal class UpdatePersonContactCommandValidator : AbstractValidator<UpdatePersonContactCommand>
{
    public UpdatePersonContactCommandValidator()
    {
        RuleFor(x => x.SubmissionNo).NotNull();
        RuleFor(x => x.Contacts).NotEmpty();
        RuleForEach(x => x.Contacts).SetValidator(new UpdatePersonContactModelValidator());
    }
}
public class UpdatePersonContactModelValidator : AbstractValidator<UpdatePersonContactModel>
{
    public UpdatePersonContactModelValidator()
    {
        RuleFor(x => x.CountryId).NotNull();
        RuleFor(x => x.ContactValue).MaximumLength(50);
    }
}
