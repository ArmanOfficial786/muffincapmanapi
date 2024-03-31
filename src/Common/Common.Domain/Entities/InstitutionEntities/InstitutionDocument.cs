using Common.Domain.Entities.LookupEntities;
using Common.Domain.Enums;

namespace Common.Domain.Entities.InstitutionEntities;

public class InstitutionDocument
{
    public Guid InstitutionId { get; set; }

    public int SeqNo { get; set; }

    public int DocumentTypeId { get; set; }

    public string? DocumentNo { get; set; }

    public string? IssuedBy { get; set; }

    public DateOnly? IssueDate { get; set; }

    public string? File { get; set; }

    public DateOnly? FromDate { get; set; }

    public DateOnly? ToDate { get; set; }

    public virtual DocumentType DocumentType { get; set; } 


    public InstitutionDocument(Guid institutionId, int seqNo, int documentTypeId,   string? documentNo, string? issuedBy, DateOnly? issueDate, string? file, DateOnly? fromDate, DateOnly? toDate, DocumentType documentType)
    {
        InstitutionId = institutionId;
        SeqNo = seqNo;
        DocumentTypeId = documentTypeId;
        DocumentNo = documentNo;
        IssuedBy = issuedBy;
        IssueDate = issueDate;
        File = file;
        FromDate = fromDate;
        ToDate = toDate;
        DocumentType = documentType;
    }
     
}
