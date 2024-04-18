namespace Onboarding.Domain.Entities.PersonEntities;

public class DirtyPersonDocument : BasePersonDocument
{
    public DirtyPersonDocument( string? documentNo, string? issuedBy, DateOnly? issueDate, string? file, DocumentType documentType)
    : base(documentNo, issuedBy, issueDate, file, documentType)
    {
    }
#pragma warning disable CS8618
    private DirtyPersonDocument() { }
}
