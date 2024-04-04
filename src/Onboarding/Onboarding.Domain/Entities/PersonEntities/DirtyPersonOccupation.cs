using Common.Domain.Entities.LookupEntities;
using Common.Domain.Entities.PersonEntities;

namespace Onboarding.Domain.Entities.PersonEntities;

#pragma warning disable S2094
public class DirtyPersonOccupation : PersonOccupation
{
    public DirtyPersonOccupation(Guid personId, int seqNo, int? occupationTypeId, decimal annualIncome, DateOnly? fromDate,   OccupationType? occupation, Person person) : base(personId, seqNo, occupationTypeId, annualIncome, fromDate, occupation, person)
    {
    }
}
