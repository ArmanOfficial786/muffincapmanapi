namespace Onboarding.Application.Commands.Institution.DirtyInstitutionContactCommands.CreateDirtyInstitutionContact;
public class CreateDirtyInstitutionContactCommand : IRequest<Response<DirtyInstitutionContactViewModel>>
{

    public int SeqNo { get; private set; } 
    public ContactType ContactType { get; private set; }
    public string ContactValue { get; private set; }
    public int  CountryId { get; private set; }
    public CreateDirtyInstitutionContactCommand(int seqNo,ContactType contactType, string contactValue, int countryId)
    {
        SeqNo = seqNo;
        ContactType= contactType;
        ContactValue = contactValue;
        CountryId = countryId;
    }
}
