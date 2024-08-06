namespace Shared.Application.ViewModels.CommandViewModels.PersonViewModels;
public record PersonDocumentViewModel
{
    public string DocumentNo { get; set; }
    public string IssuedBy { get; set; }
    public DateOnly? IssueDate { get; set; }
    public string File { get; set; }
    public Guid DocumentTypeId { get; set; }

    public PersonDocumentViewModel(string documentNo, string issuedBy, DateOnly? issueDate, string file, Guid documentTypeId)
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
