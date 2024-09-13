namespace Onboarding.Application.Commands.InstitutionRegistration.InstitutionContactCommands.UpdateInstitutionContact;
public class UpdateInstitutionContactCommand : IRequest<Response<InstitutionQueryViewModel>>
{
    public Guid Id { get; set; }
    public List<UpdateInstitutionContactModel> Contacts { get; set; } = [];
    public UpdateInstitutionContactCommand(Guid id)
    {
        Id = id;
    }
}
public class UpdateInstitutionContactModel
{
    public Guid? Id { get; set; }
    public int SeqNo { get; set; }
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public ContactType ContactType { get; set; }
    public string? ContactValue { get; set; }
    public string? CountryCode { get; set; }

    public UpdateInstitutionContactModel(Guid? id, int seqNo, ContactType contactType, string? contactValue, string? countryCode)
    {
        Id = id;
        SeqNo = seqNo;
        ContactType = contactType;
        ContactValue = contactValue;
        CountryCode = countryCode;
    }
}
