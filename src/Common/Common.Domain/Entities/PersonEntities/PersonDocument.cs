using Common.Domain.Entities.LookupEntities;

namespace Common.Domain.Entities.PersonEntities;

public class PersonDocument
{
    public Guid PersonId { get; set; }

    public int DocumentTypeId { get; set; }

    public string? DocumentNo { get; set; }

    public string? IssuedBy { get; set; }

    public DateOnly? IssueDate { get; set; }

    public string? File { get; set; }

    public virtual DocumentType DocumentType { get; set; } 

    public virtual Person Person { get; set; }  

    public PersonDocument(Guid personId, int documentTypeId, string? documentNo, string? issuedBy, DateOnly? issueDate, string? file, DocumentType documentType, Person person)
    {
        PersonId = personId;
        DocumentTypeId = documentTypeId;
        DocumentNo = documentNo;
        IssuedBy = issuedBy;
        IssueDate = issueDate;
        File = file;
        DocumentType = documentType;
        Person = person;
    }
}
