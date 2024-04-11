

namespace Onboarding.Domain.Entities.InstitutionEntities;

#pragma warning disable S2094
public class DirtyInstitutionContactPerson : BaseInstitutionContactPerson
{
    public DirtyInstitutionContactPerson(Guid institutionId, int seqNo, Guid? personId, DateOnly? fromDate, DateOnly? toDate,InstitutionDesignation designation) : base(institutionId, seqNo, personId, fromDate, toDate,designation)
    {
    }
}
