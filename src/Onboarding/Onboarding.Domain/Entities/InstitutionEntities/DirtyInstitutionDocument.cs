namespace Onboarding.Domain.Entities.InstitutionEntities;

public class DirtyInstitutionDocument : BaseInstitutionDocument
{
    public DirtyInstitutionDocument(int seqNo, DocumentType documentType, string documentNo, string? issuedBy, DateOnly? issueDate, string? file)
    : base(seqNo, documentType, documentNo, issuedBy, issueDate, file)
    {
    }
    private DirtyInstitutionDocument() { }
}
