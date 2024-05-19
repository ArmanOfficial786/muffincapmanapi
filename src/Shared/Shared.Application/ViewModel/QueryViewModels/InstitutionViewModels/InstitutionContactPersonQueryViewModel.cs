namespace Shared.Application.ViewModel.QueryViewModels.InstitutionViewModels;
public class InstitutionContactPersonViewModel
{
    public Guid Id { get; set; }
    public Guid PersonId { get; set; }
    public int SeqNo { get; set; }
    public string InstitutionDesignationId { get; set; }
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
