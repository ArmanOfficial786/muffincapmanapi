using Shared.Application.ViewModel.CommonViewModel;
 
namespace Shared.Application.ViewModel.QueryViewModels.InstitutionViewModels;
public record InstitutionDocumentQueryViewModel
{
    public Guid Id { get; init; }
    public int SeqNo { get; init; } 
    public string DocumentNo { get; init; }  
    public string File { get; init; }
    public Guid DocumentTypeId { get; init; } 

    public InstitutionDocumentQueryViewModel(Guid id, int seqNo, string documentNo , string file, Guid documentTypeId)
    {
        Id = id;
        SeqNo = seqNo;
        DocumentNo = documentNo; 
        File = file;
        DocumentTypeId = documentTypeId;
    }

    public class Mapping:Profile
    {
        public Mapping()
        {
            CreateMap<DirtyInstitutionDocument, InstitutionDocumentQueryViewModel>();
        }
    }


}
