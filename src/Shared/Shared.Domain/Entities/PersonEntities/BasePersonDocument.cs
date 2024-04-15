
namespace Shared.Domain.Entities.PersonEntities;

public abstract class BasePersonDocument
{
    public Guid PersonId { get; set; }

    public int DocumentTypeId { get; set; }

    public string? DocumentNo { get; set; }

    public string? IssuedBy { get; set; }

    public DateOnly? IssueDate { get; set; }

    public string? File { get; set; }

    public virtual DocumentType DocumentType { get; set; }


    public BasePersonDocument(Guid personId, int documentTypeId, string? documentNo, string? issuedBy, DateOnly? issueDate, string? file, DocumentType documentType)
    {
        PersonId = personId;
        DocumentTypeId = documentTypeId;
        DocumentNo = documentNo;
        IssuedBy = issuedBy;
        IssueDate = issueDate;
        File = file;
        DocumentType = documentType;
    }
#pragma warning disable CS8618
    public BasePersonDocument() { }
}
