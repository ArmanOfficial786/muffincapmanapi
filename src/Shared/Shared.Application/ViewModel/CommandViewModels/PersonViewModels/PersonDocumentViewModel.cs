using Shared.Application.ViewModel.CommonViewModel;

namespace Shared.Application.ViewModel.CommandViewModels.PersonViewModels;
public record PersonDocumentViewModel
{
    public string DocumentNo { get; init; }
    public string File { get; init; }
    public Guid DocumentTypeId { get; init; }

    public PersonDocumentViewModel(string documentNo, string file, Guid documentTypeId)
    {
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
