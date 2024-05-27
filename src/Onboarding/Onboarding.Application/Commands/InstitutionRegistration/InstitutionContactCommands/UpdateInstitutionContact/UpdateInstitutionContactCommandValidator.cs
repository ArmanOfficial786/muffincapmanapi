namespace Onboarding.Application.Commands.InstitutionRegistration.InstitutionContactCommands.UpdateInstitutionContact;
public class UpdateInstitutionContactCommandValidator : AbstractValidator<UpdateInstitutionContactCommand>
{
    public UpdateInstitutionContactCommandValidator()
    {
        RuleFor(x => x.SubmissionNo).NotNull();
        RuleForEach(x => x.Contacts).NotEmpty();
        RuleForEach(x => x.Contacts).SetValidator(new UpdateInstitutionContactModelValidator());
    }
}
public class UpdateInstitutionContactModelValidator : AbstractValidator<UpdateInstitutionContactModel>
{
    public UpdateInstitutionContactModelValidator()
    {
        RuleFor(x => x.CountryId).NotNull();
        RuleFor(x => x.ContactValue).MaximumLength(50);
    }
}
