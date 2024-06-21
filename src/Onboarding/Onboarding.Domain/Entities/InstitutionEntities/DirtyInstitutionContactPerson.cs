namespace Onboarding.Domain.Entities.InstitutionEntities;

public class DirtyInstitutionContactPerson : BaseInstitutionContactPerson
{
    public DirtyPerson Person { get; set; }

    public DirtyInstitutionContactPerson(int seqNo, DirtyPerson person, InstitutionDesignation designation)
    : base(seqNo, designation)
    {
        Person = person;
    }

    public void UpdateInstitutionContactPerson(int seqNo, InstitutionDesignation designation)
    {
        SeqNo = seqNo;
        InstitutionDesignation = designation;
    }
#pragma warning disable CS8618
    private DirtyInstitutionContactPerson() { }
}
