namespace Onboarding.Domain.Entities.PersonEntities;

public class DirtyPersonOccupation : BasePersonOccupation
{


    public virtual DirtyPerson Person { get; set; }

    public DirtyPersonOccupation( int seqNo, decimal annualIncome, DateOnly? fromDate, DateOnly? toDate, OccupationType? occupation, DirtyPerson person)
        : base( seqNo, annualIncome, fromDate, toDate, occupation)
    {

        Person = person;
    }
#pragma warning disable CS8618
    private DirtyPersonOccupation() { }
}
