namespace Onboarding.Domain.Entities.PersonEntities;

public class DirtyPersonOccupation : BasePersonOccupation
{
    public DirtyPersonOccupation(int seqNo, decimal annualIncome, OccupationType? occupation)
        : base(seqNo, annualIncome, occupation)
    {
    }
#pragma warning disable CS8618
    private DirtyPersonOccupation() { }
}
