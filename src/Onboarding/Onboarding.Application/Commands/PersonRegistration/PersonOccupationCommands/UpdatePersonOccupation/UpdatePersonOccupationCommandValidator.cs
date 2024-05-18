namespace Onboarding.Application.Commands.PersonRegistration.PersonOccupationCommands.UpdatePersonOccupation;
public class UpdatePersonOccupationCommandValidator : AbstractValidator<UpdatePersonOccupationCommand>
{
    public UpdatePersonOccupationCommandValidator()
    {
        RuleFor(x => x.SubmissionNo).NotNull();
    }
}
public class UpdatePersonOccupationModelValidator : AbstractValidator<UpdatePersonOccupationModel>
{
    public UpdatePersonOccupationModelValidator()
    {
        RuleFor(x => x.OccupationTypeId).NotEmpty();
    }
}
