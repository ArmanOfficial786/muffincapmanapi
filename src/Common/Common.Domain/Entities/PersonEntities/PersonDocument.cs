namespace Common.Domain.Entities.PersonEntities;

public class PersonDocument : BasePersonDocument
{


    public virtual Person Person { get; set; }

    public PersonDocument(Guid personId, int documentTypeId, string? documentNo, string? issuedBy, DateOnly? issueDate, string? file, DocumentType documentType, Person person)
    : base(personId, documentTypeId, documentNo, issuedBy, issueDate, file, documentType)
    {
        Person = person;
    }
#pragma warning disable CS8618
    private PersonDocument() { }
}
