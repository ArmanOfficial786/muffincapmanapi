namespace Onboarding.Domain.Entities.PersonEntities;

public class DirtyPersonOccupation : BasePersonOccupation
{
    public DirtyPersonOccupation( int seqNo, decimal annualIncome, DateOnly? fromDate, DateOnly? toDate, OccupationType? occupation)
        : base( seqNo, annualIncome, fromDate, toDate, occupation)
    {
    }
#pragma warning disable CS8618
    private DirtyPersonOccupation() { }
}
