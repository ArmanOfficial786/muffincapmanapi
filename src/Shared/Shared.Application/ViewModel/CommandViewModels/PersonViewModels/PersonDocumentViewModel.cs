namespace Shared.Application.ViewModel.CommandViewModels.PersonViewModels;
public record PersonDocumentViewModel
{
    public string DocumentNo { get; set; }
    public string IssuedBy { get; set; }
    public string File { get; set; }
    public Guid DocumentTypeId { get; set; }

    public PersonDocumentViewModel(string documentNo, string issuedBy, string file, Guid documentTypeId)
    { 
        DocumentNo = documentNo;
        IssuedBy = issuedBy;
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
