namespace Onboarding.Application.Commands.InstitutionRegistration.InstitutionPersonInfoCommands.UpdateInstitutionPersonInfo;
public record UpdateInstitutionPersonInfoCommand : IRequest<Response<InstitutionQueryViewModel>>
{
    public long SubmissionNo { get; set; }
    public List<UpdateInstitutionPersonModel> Persons { get; set; } = new();
    public UpdateInstitutionPersonInfoCommand(long submissionNo)
    {
        SubmissionNo = submissionNo;
    }
}

public class UpdateInstitutionPersonModel
{
    public Guid? Id { get; set; }
    public int SeqNo { get; set; }
    public Guid InstitutionDesignation { get; set; }
    public RelativeCommandViewModel Person { get; set; }
    public UpdateInstitutionPersonModel(Guid? id, int seqNo, Guid institutiondesignation, RelativeCommandViewModel person)
    {
        Id = id;
        SeqNo = seqNo;
        InstitutionDesignation = institutiondesignation;
        Person = person;
    }
}
