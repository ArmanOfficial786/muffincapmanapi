using Security.Domain.Entities.BaseEntities;

namespace Shared.Domain.Entities.InstitutionEntities;

public abstract class BaseInstitutionDocument : BaseDatedEntity
{
    public int SeqNo { get; set; }
    [MaxLength(100)]
    public string? DocumentNo { get; set; }
    [MaxLength(100)]
    public string? IssuedBy { get; set; }
    public DateOnly? IssueDate { get; set; }
    [MaxLength(256)]
    public string? File { get; set; }
    public DocumentType DocumentType { get; set; }

    public BaseInstitutionDocument(int seqNo, DocumentType documentType, string? documentNo, string? issuedBy, DateOnly? issueDate, string? file)
    {
        SeqNo = seqNo;
        DocumentType = documentType;
        DocumentNo = documentNo;
        IssuedBy = issuedBy;
        IssueDate = issueDate;
        File = file;
    }
#pragma warning disable CS8618
    protected BaseInstitutionDocument() { }

    public void updateInstitutionDocument(int seqNo,
        DocumentType documentType,
        string? documentNo, 
        string? issuedBy,
        DateOnly? issueDate,
        string? file)
    {
        SeqNo = seqNo;
        DocumentType = documentType;
        DocumentNo = documentNo;
        IssuedBy = issuedBy;
        IssueDate = issueDate;
        File = file;
    }

}
