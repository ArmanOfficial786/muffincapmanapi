namespace Onboarding.Domain.Entities.InstitutionEntities;

public class DirtyInstitutionDocument : BaseInstitutionDocument
{
    public DirtyInstitutionDocument(Guid institutionId, int seqNo, int documentTypeId, string? documentNo, string? issuedBy, DateOnly? issueDate, string? file,DocumentType documentType)
    : base(institutionId, seqNo, documentTypeId, documentNo, issuedBy, issueDate, file, documentType)
    {

    }
    private DirtyInstitutionDocument() { }


}
