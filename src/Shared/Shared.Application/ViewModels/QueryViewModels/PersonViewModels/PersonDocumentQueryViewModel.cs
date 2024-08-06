namespace Shared.Application.ViewModels.QueryViewModels.PersonViewModels;
public record PersonDocumentQueryViewModel
{
    public Guid Id { get; set; }
    public string DocumentNo { get; set; }
    public string IssuedBy { get; set; }
    public DateOnly? IssueDate { get; set; }
    public string File { get; set; }
    public LookupViewModel DocumentType { get; set; }

    public PersonDocumentQueryViewModel(Guid id, string documentNo, string issuedBy, string file, LookupViewModel documentType)
    {
        Id = id;
        DocumentNo = documentNo;
        IssuedBy = issuedBy;
        File = file;
        DocumentType = documentType;
    }

    public class Mapping : Profile
    {
        public Mapping()
        {
            _ = CreateMap<DirtyPersonDocument, PersonDocumentQueryViewModel>();
            _ = CreateMap<PersonDocument, PersonDocumentQueryViewModel>();
        }
    }
}
