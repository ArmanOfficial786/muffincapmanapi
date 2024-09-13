namespace Shared.Application.ViewModels.CommandViewModels.InstitutionViewModels;
public record InstitutionDocumentViewModel
{
    public string DocumentNo { get; set; }
    public string File { get; set; }
    public Guid DocumentTypeId { get; set; }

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
            _ = CreateMap<DirtyInstitutionDocument, InstitutionDocumentViewModel>();
        }
    }


}
