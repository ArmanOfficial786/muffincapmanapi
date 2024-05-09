namespace Onboarding.Application.Commands.PersonRegistration.PersonOccupationCommands.CreatePersonOccupation;
public record CreatePersonOccupationCommand : IRequest<Response<PersonQueryViewModel>>
{

    public long SubmissionNo { get; set; }
    public List<PersonOccupationModel> Occupations { get; set; }


    public CreatePersonOccupationCommand(long submissionNo, List<PersonOccupationModel> occupations)
    {
        SubmissionNo = submissionNo;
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
