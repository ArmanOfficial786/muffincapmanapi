namespace Onboarding.Application.ViewModels.Institution;
public class DirtyInstitutionContactPersonViewModel
{
    public Guid ContactId {  get; init; }
     public Guid PersonId { get; init; }
    public int SeqNo { get; init; }
    public string InstitutionDesignationId { get; init; }
    public DirtyInstitutionContactPersonViewModel(Guid contactId, Guid personId, int seqNo, string institutionDesignationId)
    {
        ContactId = contactId;
        PersonId = personId;
        SeqNo = seqNo;
        InstitutionDesignationId = institutionDesignationId;
    }
    public class Mapping : Profile
    {
        public Mapping()
        {
            CreateMap<DirtyInstitutionContactPerson, DirtyInstitutionContactPersonViewModel>();
        }
    }
}
