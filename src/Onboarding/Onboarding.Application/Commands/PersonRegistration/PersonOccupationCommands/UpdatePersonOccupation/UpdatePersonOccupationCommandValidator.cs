namespace Onboarding.Application.Commands.PersonRegistration.PersonOccupationCommands.UpdatePersonOccupation;
public class UpdatePersonOccupationCommandValidator : AbstractValidator<UpdatePersonOccupationCommand>
{
    public UpdatePersonOccupationCommandValidator()
    {
        _ = RuleFor(x => x.SubmissionNo).NotNull().NotEmpty();
        _ = RuleForEach(x => x.Occupations).NotEmpty();
        _ = RuleForEach(x => x.Occupations).SetValidator(new UpdatePersonOccupationModelValidator());
    }
}
public class UpdatePersonOccupationModelValidator : AbstractValidator<UpdatePersonOccupationModel>
{
    public UpdatePersonOccupationModelValidator()
    {
        _ = RuleFor(x => x.OccupationTypeId).NotEmpty();
    }
}
