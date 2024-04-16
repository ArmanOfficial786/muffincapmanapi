namespace Shared.Domain.Entities.InstitutionEntities;

public abstract class BaseInstitutionDocument : BaseDatedEntity
{
    public Guid InstitutionId { get; set; }

    public int SeqNo { get; set; }

    public int DocumentTypeId { get; set; }

    public string? DocumentNo { get; set; }

    public string? IssuedBy { get; set; }

    public DateOnly? IssueDate { get; set; }

    public string? File { get; set; } 

    public virtual DocumentType DocumentType { get; set; }


    public BaseInstitutionDocument(Guid institutionId, int seqNo, int documentTypeId, string? documentNo, string? issuedBy, DateOnly? issueDate, string? file,  DocumentType documentType)
    {
        InstitutionId = institutionId;
        SeqNo = seqNo;
        DocumentTypeId = documentTypeId;
        DocumentNo = documentNo;
        IssuedBy = issuedBy;
        IssueDate = issueDate;
        File = file; 
        DocumentType = documentType;
    }
#pragma warning disable CS8618
    protected BaseInstitutionDocument() { }

}
