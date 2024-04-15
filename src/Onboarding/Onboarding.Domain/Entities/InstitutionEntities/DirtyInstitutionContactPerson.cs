namespace Onboarding.Domain.Entities.InstitutionEntities;

public class DirtyInstitutionContactPerson : BaseInstitutionContactPerson
{
    public Person Person { get; set; }

    public DirtyInstitutionContactPerson(int seqNo, Person person, InstitutionDesignation designation)
    : base(seqNo, designation)
    {
        Person = person;
    }
#pragma warning disable CS8618
    private DirtyInstitutionContactPerson() { }
}
