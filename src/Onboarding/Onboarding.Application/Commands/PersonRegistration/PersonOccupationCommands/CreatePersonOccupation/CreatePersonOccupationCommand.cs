namespace Onboarding.Application.Commands.PersonRegistration.PersonOccupationCommands.CreatePersonOccupation;
public class CreatePersonOccupationCommand:IRequest<Response<PersonOccupationQueryViewModel>>
{

    public decimal AnnualIncome { get; init; }
    public Guid OccupationTypeId { get; init; }
    public CreatePersonOccupationCommand(decimal annualIncome, Guid occupationTypeId)
    {
        AnnualIncome = annualIncome;
        OccupationTypeId = occupationTypeId;
    }

}
