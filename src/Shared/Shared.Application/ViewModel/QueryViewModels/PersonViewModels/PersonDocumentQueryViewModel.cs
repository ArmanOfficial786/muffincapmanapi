using Shared.Application.ViewModel.CommonViewModel;

namespace Shared.Application.ViewModel.QueryViewModels.PersonViewModels;
public record PersonDocumentQueryViewModel
{
    public Guid Id { get; init; }
    public string DocumentNo { get; init; }
    public string File { get; init; } 
    public Guid DocumentTypeId { get; init; }

    public PersonDocumentQueryViewModel(Guid id, string documentNo, string file, Guid documentTypeId)
    {
        Id = id;
        DocumentNo = documentNo;
        File = file;
        DocumentTypeId = documentTypeId;
    }

    public class Mapping : Profile
    {
        public Mapping()
        {
            CreateMap<DirtyPersonDocument, PersonDocumentQueryViewModel>();
        }
    }
}
