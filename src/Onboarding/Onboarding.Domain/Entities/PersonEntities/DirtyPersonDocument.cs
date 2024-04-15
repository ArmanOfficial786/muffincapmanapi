namespace Onboarding.Domain.Entities.PersonEntities;

public class DirtyPersonDocument : BasePersonDocument
{


    public virtual DirtyPerson Person { get; set; }

    public DirtyPersonDocument( string? documentNo, string? issuedBy, DateOnly? issueDate, string? file, DocumentType documentType, DirtyPerson person)
    : base(documentNo, issuedBy, issueDate, file, documentType)
    {
        Person = person;
    }
#pragma warning disable CS8618
    private DirtyPersonDocument() { }
}
