namespace Onboarding.Domain.Entities.PersonEntities;

public class DirtyPersonDocument : BasePersonDocument
{


    public virtual DirtyPerson Person { get; set; }

    public DirtyPersonDocument(Guid personId, int documentTypeId, string? documentNo, string? issuedBy, DateOnly? issueDate, string? file, DocumentType documentType, DirtyPerson person)
    : base(personId, documentTypeId, documentNo, issuedBy, issueDate, file, documentType)
    {
        Person = person;
    }
}
