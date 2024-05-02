using Shared.Application.ViewModel.CommonViewModel;

namespace Shared.Application.ViewModel.CommandViewModels.InstitutionViewModels;
public record InstitutionDocumentViewModel
{  
    public string DocumentNo { get; init; }
    public string File { get; init; }
    public Guid DocumentTypeId { get; init; }

    public InstitutionDocumentViewModel(string documentNo, string file, Guid documentTypeId)
    {  
        DocumentNo = documentNo;
        File = file;
        DocumentTypeId = documentTypeId;
    }

    public class Mapping : Profile
    {
        public Mapping()
        {
            CreateMap<DirtyInstitutionDocument, InstitutionDocumentViewModel>();
        }
    }


}
