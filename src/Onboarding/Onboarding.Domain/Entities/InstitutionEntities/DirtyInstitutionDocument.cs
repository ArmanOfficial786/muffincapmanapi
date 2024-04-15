namespace Onboarding.Domain.Entities.InstitutionEntities;

public class DirtyInstitutionDocument : BaseInstitutionDocument
{
    public DirtyInstitutionDocument(Guid institutionId, int seqNo, int documentTypeId, string? documentNo, string? issuedBy, DateOnly? issueDate, string? file, DateOnly? fromDate, DateOnly? toDate, DocumentType documentType)
    : base(institutionId, seqNo, documentTypeId, documentNo, issuedBy, issueDate, file, fromDate, toDate, documentType)
    {

    }
    private DirtyInstitutionDocument() { }


}
