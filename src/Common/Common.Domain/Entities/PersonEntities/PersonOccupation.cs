namespace Common.Domain.Entities.PersonEntities;

public class PersonOccupation : BasePersonOccupation
{

    public PersonOccupation(int seqNo, decimal annualIncome, OccupationType? occupation)
        : base(seqNo, annualIncome, occupation)
    {

    }
#pragma warning disable CS8618
    private PersonOccupation() { }
}
