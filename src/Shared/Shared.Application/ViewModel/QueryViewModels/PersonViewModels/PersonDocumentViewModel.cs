using Shared.Application.ViewModel.CommonViewModel;

namespace Shared.Application.ViewModel.QueryViewModels.PersonViewModels;
public record PersonDocumentViewModel
{
    public Guid Id { get; init; }
    public string DocumentNo { get; init; }
    public string File { get; init; } 
    public Guid DocumentTypeId { get; init; }

    public PersonDocumentViewModel(Guid id, string documentNo, string file, Guid documentTypeId)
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
            CreateMap<DirtyPersonDocument, PersonDocumentViewModel>();
        }
    }
}
