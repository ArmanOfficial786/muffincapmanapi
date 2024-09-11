namespace Onboarding.Domain.Entities.InstitutionEntities;

public class DirtyInstitutionContactPerson : BaseInstitutionContactPerson
{
    public DirtyPerson Person { get; set; }

    public DirtyInstitutionContactPerson(int seqNo, DirtyPerson person, InstitutionDesignation designation)
    : base(seqNo, designation)
    {
        Person = person;
    }
#pragma warning disable CS8618
    private DirtyInstitutionContactPerson() { }
}
