namespace Onboarding.Application.Commands.PersonRegistration.PersonContactCommands.UpdatePersonContact;
internal class UpdatePersonContactCommandValidator : AbstractValidator<UpdatePersonContactCommand>
{
    public UpdatePersonContactCommandValidator()
    {
        _ = RuleFor(x => x.SubmissionNo).NotNull();
        _ = RuleFor(x => x.Contacts).NotEmpty();
        _ = RuleForEach(x => x.Contacts).SetValidator(new UpdatePersonContactModelValidator());
    }
}
public class UpdatePersonContactModelValidator : AbstractValidator<UpdatePersonContactModel>
{
    public UpdatePersonContactModelValidator()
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
