



using Common.Domain.Entities.InstitutionEntities;

namespace Onboarding.Domain.Entities.InstitutionEntities;

#pragma warning disable S2094
public class DirtyInstitutionContactPersonInfo : InstitutionContactPersonInfo
{
    public DirtyInstitutionContactPersonInfo(Guid institutionId, int seqNo, Guid? personId, DateOnly? fromDate,  DirtyInstitutionDesignation? designation, Person? person) : base(institutionId, seqNo, personId, fromDate,   designation, person)
    {
    }
}
