namespace Shared.Application.ViewModel.QueryViewModels.InstitutionViewModels;
public record InstitutionDocumentQueryViewModel
{
    public Guid Id { get; set; }
    public int SeqNo { get; set; }
    public string DocumentNo { get; set; }
    public string File { get; set; }
    public Guid DocumentTypeId { get; set; }

    public InstitutionDocumentQueryViewModel(Guid id, int seqNo, string documentNo, string file, Guid documentTypeId)
    {
        Id = id;
        SeqNo = seqNo;
        DocumentNo = documentNo;
        File = file;
        DocumentTypeId = documentTypeId;
    }

    public class Mapping : Profile
    {
        public Mapping()
        {
            CreateMap<DirtyInstitutionDocument, InstitutionDocumentQueryViewModel>();
            CreateMap<InstitutionDocument, InstitutionDocumentQueryViewModel>();
        }
    }


}
