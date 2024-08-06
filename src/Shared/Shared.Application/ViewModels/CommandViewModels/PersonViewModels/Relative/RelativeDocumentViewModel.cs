namespace Shared.Application.ViewModels.CommandViewModels.PersonViewModels.Relative;
public class RelativeDocumentViewModel
{

    public Guid? Id { get; set; }
    public string DocumentNo { get; set; }
    public string IssuedBy { get; set; }
    public DateOnly? IssueDate { get; set; }
    public string File { get; set; }
    public Guid DocumentTypeId { get; set; }

    public RelativeDocumentViewModel(string documentNo, string issuedBy, DateOnly? issueDate, string file, Guid documentTypeId)
    {
        DocumentNo = documentNo;
        IssuedBy = issuedBy;
        IssueDate = issueDate;
        File = file;
        DocumentTypeId = documentTypeId;
    }

    public class Mapping : Profile
    {
        public Mapping()
        {
            _ = CreateMap<DirtyPersonDocument, PersonDocumentViewModel>();
        }
    }
}
