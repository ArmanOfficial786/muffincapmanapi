namespace Common.Domain.Entities.PersonEntities;

public class PersonDocument : BasePersonDocument
{
    public PersonDocument(string? documentNo, string? issuedBy, DateOnly? issueDate, string? file, DocumentType documentType)
    : base(documentNo, issuedBy, issueDate, file, documentType)
    {
    }
#pragma warning disable CS8618
    private PersonDocument() { }
}
