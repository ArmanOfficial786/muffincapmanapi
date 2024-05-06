using Shared.Application.ViewModel.CommonViewModel;

namespace Shared.Application.ViewModel.QueryViewModels.PersonViewModels;
public record PersonDocumentQueryViewModel
{
    public Guid Id { get; init; }
    public string DocumentNo { get; init; }
    public string File { get; init; } 
    public DocumentType DocumentType { get; init; }

    public PersonDocumentQueryViewModel(Guid id, string documentNo, string file, DocumentType documentType)
    {
        Id = id;
        DocumentNo = documentNo;
        File = file;
        DocumentType = documentType;
    }

    public class Mapping : Profile
    {
        public Mapping()
        {
            CreateMap<DirtyPersonDocument, PersonDocumentQueryViewModel>();
        }
    }
}
