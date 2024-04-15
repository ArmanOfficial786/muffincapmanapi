namespace Onboarding.Domain.Entities.InstitutionEntities;

public class DirtyInstitutionContactPerson : BaseInstitutionContactPerson
{
    public virtual Person? Person { get; set; }

    public DirtyInstitutionContactPerson(Guid institutionId, int seqNo, Guid? personId, DateOnly? fromDate, DateOnly? toDate, InstitutionDesignation designation, Person? person)
    : base(institutionId, seqNo, personId, fromDate, toDate, designation)
    {

        Person = person;
    }
#pragma warning disable CS8618
    private DirtyInstitutionContactPerson() { }
}
