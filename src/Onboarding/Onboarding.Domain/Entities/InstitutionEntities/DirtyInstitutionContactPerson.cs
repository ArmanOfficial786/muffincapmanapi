using Common.Domain.Entities.InstitutionEntities;
using Common.Domain.Entities.LookupEntities;

namespace Onboarding.Domain.Entities.InstitutionEntities;

#pragma warning disable S2094
public class DirtyInstitutionContactPerson : InstitutionContactPerson
{
    public DirtyInstitutionContactPerson(Guid institutionId, int seqNo, Guid? personId, DateOnly? fromDate, DateOnly? toDate, InstitutionDesignation? designation, Person? person) : base(institutionId, seqNo, personId, fromDate, toDate, designation, person)
    {
    }
}
