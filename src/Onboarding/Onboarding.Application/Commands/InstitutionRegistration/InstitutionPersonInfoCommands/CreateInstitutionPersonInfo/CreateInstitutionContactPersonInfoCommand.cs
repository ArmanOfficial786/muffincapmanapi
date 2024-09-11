namespace Onboarding.Application.Commands.InstitutionRegistration.InstitutionPersonInfoCommands.CreateInstitutionPersonInfo;
public record CreateInstitutionContactPersonInfoCommand : IRequest<Response<InstitutionQueryViewModel>>
{
    public Guid Id { get; set; }
    public List<InstitutionPersonModel> Persons { get; set; } = [];
    public CreateInstitutionContactPersonInfoCommand(Guid id)
    {
        Id = id;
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
