namespace Shared.Application.ViewModel.QueryViewModels.InstitutionViewModels;
public class InstitutionContactPersonViewModel
{
    public Guid Id {  get; init; }
     public Guid PersonId { get; init; } 
    public int SeqNo {  get; init; }
    public string InstitutionDesignationId { get; init; }
    public InstitutionContactPersonViewModel(Guid id, Guid personId, int seqNo, string institutionDesignationId)
    {
        Id = id;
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
