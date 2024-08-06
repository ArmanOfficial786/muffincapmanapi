namespace Shared.Application.ViewModels.QueryViewModels.InstitutionViewModels;
public record InstitutionDocumentQueryViewModel
{
    public Guid Id { get; set; }
    public int SeqNo { get; set; }
    public string DocumentNo { get; set; }
    public string IssuedBy { get; set; }
    public DateOnly? IssueDate { get; set; }
    public string File { get; set; }
    public Guid DocumentTypeId { get; set; }

    public InstitutionDocumentQueryViewModel(
        Guid id,
        int seqNo,
        string documentNo,
        string issuedBy,
        DateOnly? issueDate,
        string file,
        Guid documentTypeId)
    {
        Id = id;
        SeqNo = seqNo;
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
            _ = CreateMap<DirtyInstitutionDocument, InstitutionDocumentQueryViewModel>();
            _ = CreateMap<InstitutionDocument, InstitutionDocumentQueryViewModel>();
        }
    }


}
