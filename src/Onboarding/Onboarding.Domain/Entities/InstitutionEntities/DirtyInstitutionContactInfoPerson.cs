



using Common.Domain.Entities.InstitutionEntities;

namespace Onboarding.Domain.Entities.InstitutionEntities;

#pragma warning disable S2094
public class DirtyInstitutionContactInfoPerson : InstitutionContactPersonInfo
{
    public DirtyInstitutionContactInfoPerson(Guid institutionId, int seqNo, Guid? personId, DateOnly? fromDate, DateOnly? toDate, DirtyInstitutionDesignation? designation, Person? person) : base(institutionId, seqNo, personId, fromDate, toDate, designation, person)
    {
    }
}
