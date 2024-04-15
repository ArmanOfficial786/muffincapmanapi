namespace Common.Domain.Entities.PersonEntities;

public class PersonOccupation : BasePersonOccupation
{ 

    public PersonOccupation( int seqNo, decimal annualIncome, DateOnly? fromDate, DateOnly? toDate, OccupationType? occupation)
        : base( seqNo, annualIncome, fromDate, toDate, occupation)
    {
         
    }
#pragma warning disable CS8618
    private PersonOccupation() { }
}
