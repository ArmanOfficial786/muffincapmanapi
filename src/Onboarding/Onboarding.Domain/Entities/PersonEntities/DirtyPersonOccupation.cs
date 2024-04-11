

namespace Onboarding.Domain.Entities.PersonEntities;

#pragma warning disable S2094
public class DirtyPersonOccupation : BasePersonOccupation
{
    public DirtyPersonOccupation(Guid personId, int seqNo, int? occupationTypeId, decimal annualIncome, DateOnly? fromDate, DateOnly? toDate, OccupationType? occupation, Person person) : base(personId, seqNo, occupationTypeId, annualIncome, fromDate, toDate, occupation)
    {
    }
}
