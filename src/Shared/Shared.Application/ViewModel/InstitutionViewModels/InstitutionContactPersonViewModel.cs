namespace Shared.Application.ViewModel.InstitutionViewModels;
public class InstitutionContactPersonViewModel
{
    public Guid ContactId {  get; init; }
     public Guid PersonId { get; init; }
    public int SeqNo { get; init; }
    public string InstitutionDesignationId { get; init; }
    public InstitutionContactPersonViewModel(Guid contactId, Guid personId, int seqNo, string institutionDesignationId)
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
            CreateMap<DirtyInstitutionContactPerson, InstitutionContactPersonViewModel>();
        }
    }
}
