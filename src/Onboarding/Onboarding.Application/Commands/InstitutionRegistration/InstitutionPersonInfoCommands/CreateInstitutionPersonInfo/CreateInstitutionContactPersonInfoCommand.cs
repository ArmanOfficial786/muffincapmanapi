namespace Onboarding.Application.Commands.InstitutionRegistration.InstitutionPersonInfoCommands.CreateInstitutionPersonInfo;
public record CreateInstitutionContactPersonInfoCommand:IRequest<Response<InstitutionQueryViewModel>>
{
    public long SubmissionNo { get; set; }
    public List<InstitutionPersonModel> Persons { get; set; } = new();
    public CreateInstitutionContactPersonInfoCommand(long submissinoNo)
    {
        SubmissionNo = submissinoNo;
    }
}

public class InstitutionPersonModel
{
    public int SeqNo { get; set; }
    public Guid InstitutionDesignation { get; set; } 
    public PersonViewModel Person { get; set; }
    public InstitutionPersonModel(int seqNo, Guid institutiondesignation, PersonViewModel person)
    {
        SeqNo = seqNo;
        InstitutionDesignation = institutiondesignation;    
        Person = person; 
    }
}
