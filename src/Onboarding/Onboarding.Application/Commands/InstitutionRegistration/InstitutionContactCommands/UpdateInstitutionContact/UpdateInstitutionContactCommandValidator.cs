namespace Onboarding.Application.Commands.InstitutionRegistration.InstitutionContactCommands.UpdateInstitutionContact;
public class UpdateInstitutionContactCommandValidator : AbstractValidator<UpdateInstitutionContactCommand>
{
    public UpdateInstitutionContactCommandValidator()
    {
        _ = RuleForEach(x => x.Contacts).NotEmpty();
        _ = RuleForEach(x => x.Contacts).SetValidator(new UpdateInstitutionContactModelValidator());
    }
}
public class UpdateInstitutionContactModelValidator : AbstractValidator<UpdateInstitutionContactModel>
{
    public UpdateInstitutionContactModelValidator()
    {
        _ = RuleFor(x => x.ContactValue).MaximumLength(50);
    }
}
