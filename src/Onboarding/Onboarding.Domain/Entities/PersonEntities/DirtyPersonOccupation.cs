namespace Onboarding.Domain.Entities.PersonEntities;

public class DirtyPersonOccupation : BasePersonOccupation
{


    public virtual DirtyPerson Person { get; set; }

    public DirtyPersonOccupation(Guid personId, int seqNo, int? occupationTypeId, decimal annualIncome, DateOnly? fromDate, DateOnly? toDate, OccupationType? occupation, DirtyPerson person)
        : base(personId, seqNo, occupationTypeId, annualIncome, fromDate, toDate, occupation)
    {

        Person = person;
    }
}
