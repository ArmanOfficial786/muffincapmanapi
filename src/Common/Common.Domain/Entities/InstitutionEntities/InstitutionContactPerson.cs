using Common.Domain.Entities.LookupEntities;
using Common.Domain.Entities.PersonEntities;

namespace Common.Domain.Entities.InstitutionEntities;

public class InstitutionContactPerson
{
    public Guid InstitutionId { get; set; }

    public int SeqNo { get; set; }

    public Guid? PersonId { get; set; }

    public DateOnly? FromDate { get; set; }

    public DateOnly? ToDate { get; set; }

    public virtual InstitutionDesignation? Designation { get; set; }

    public virtual Person? Person { get; set; }

    public InstitutionContactPerson(Guid institutionId, int seqNo, Guid? personId, DateOnly? fromDate, DateOnly? toDate, InstitutionDesignation? designation, Person? person)
    {
        InstitutionId = institutionId;
        SeqNo = seqNo;
        PersonId = personId;
        FromDate = fromDate;
        ToDate = toDate;
        Designation = designation;
        Person = person;
    }
}
