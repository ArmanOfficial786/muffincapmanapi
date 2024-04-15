namespace Common.Domain.Entities.InstitutionEntities;

public class InstitutionContactPerson : BaseInstitutionContactPerson
{
    public Person Person { get; set; }

    public InstitutionContactPerson(int seqNo, Person person, InstitutionDesignation designation)
    : base(seqNo, designation)
    {
        Person = person;
    }
}
