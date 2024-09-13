namespace Onboarding.Application.Commands.PersonRegistration.PersonOccupationCommands.CreatePersonOccupation;
public record CreatePersonOccupationCommand : IRequest<Response<PersonQueryViewModel>>
{

    public Guid Id { get; set; }
    public List<PersonOccupationModel> Occupations { get; set; }


    public CreatePersonOccupationCommand(Guid id, List<PersonOccupationModel> occupations)
    {
        Id = id;
        Occupations = occupations;
    }

}


public class PersonOccupationModel
{

    public int SeqNo { get; set; }
    public decimal AnnualIncome { get; set; }
    public Guid OccupationTypeId { get; set; }
    public PersonOccupationModel(int seqNo, decimal annualIncome, Guid occupationTypeId)
    {
        SeqNo = seqNo;
        AnnualIncome = annualIncome;
        OccupationTypeId = occupationTypeId;
    }

}
