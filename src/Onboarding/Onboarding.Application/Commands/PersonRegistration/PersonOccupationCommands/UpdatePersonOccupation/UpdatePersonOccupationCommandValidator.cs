namespace Onboarding.Application.Commands.PersonRegistration.PersonOccupationCommands.UpdatePersonOccupation;
public class UpdatePersonOccupationCommandValidator : AbstractValidator<UpdatePersonOccupationCommand>
{
    public UpdatePersonOccupationCommandValidator()
    {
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
