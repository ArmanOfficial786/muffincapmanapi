namespace Common.Domain.Entities.PersonEntities;

public class PersonOccupation : BasePersonOccupation
{


    public virtual Person Person { get; set; }

    public PersonOccupation(Guid personId, int seqNo, int? occupationTypeId, decimal annualIncome, DateOnly? fromDate, DateOnly? toDate, OccupationType? occupation, Person person)
        : base(personId, seqNo, occupationTypeId, annualIncome, fromDate, toDate, occupation)
    {

        Person = person;
    }
#pragma warning disable CS8618
    private PersonOccupation() { }
}
