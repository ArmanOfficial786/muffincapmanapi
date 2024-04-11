



namespace Common.Domain.Entities.InstitutionEntities;

public class InstitutionContactPerson:BaseInstitutionContactPerson
{
    public virtual Person? Person { get; set; }

    public InstitutionContactPerson(Guid institutionId, int seqNo, Guid? personId, DateOnly? fromDate, DateOnly? toDate, InstitutionDesignation designation, Person? person)
    :base(institutionId, seqNo, personId, fromDate,toDate,designation)
    {
     
        Person = person;
    }
}
