



using Common.Domain.Entities.InstitutionEntities;
using Common.Domain.Entities.LookupEntities;
using Shared.Domain.Entities.InstitutionEntities;
using Shared.Domain.Entities.LookupEntities;

namespace Onboarding.Domain.Entities.InstitutionEntities;

#pragma warning disable S2094
public class DirtyInstitutionDocument : BaseInstitutionDocument
{
    public DirtyInstitutionDocument(Guid institutionId, int seqNo, int documentTypeId, string? documentNo, string? issuedBy, DateOnly? issueDate, string? file, DateOnly? fromDate, DateOnly? toDate, DocumentType documentType) : base(institutionId, seqNo, documentTypeId, documentNo, issuedBy, issueDate, file, fromDate, toDate, documentType)
    {
    }
}
