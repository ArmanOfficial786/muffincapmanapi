using Common.Domain.Entities.PersonEntities;

namespace Common.Domain.Entities.InstitutionEntities;

public class InstitutionContactPersonInfo:AuditableEntity
{
    public Guid InstitutionId { get; set; }

    public int SeqNo { get; set; }

    public Guid? PersonId { get; set; } 

    public DateOnly? FromDate { get; set; } 

    public virtual InstitutionDesignation? Designation { get; set; }

    public virtual Person? Person { get; set; }

    public InstitutionContactPersonInfo(Guid institutionId, int seqNo, Guid? personId, DateOnly? fromDate , InstitutionDesignation? designation, Person? person)
    {
        InstitutionId = institutionId;
        SeqNo = seqNo;
        PersonId = personId;
        FromDate = fromDate; 
        Designation = designation;
        Person = person;
    }
}
