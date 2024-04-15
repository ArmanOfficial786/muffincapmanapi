namespace Shared.Domain.Entities.InstitutionEntities;

public abstract class BaseInstitutionContactPerson
{
    public Guid InstitutionId { get; set; }

    public int SeqNo { get; set; }

    public Guid? PersonId { get; set; }

    public DateOnly? FromDate { get; set; }

    public DateOnly? ToDate { get; set; }

    public InstitutionDesignation InstitutionDesignation { get; set; }

    public BaseInstitutionContactPerson(Guid institutionId, int seqNo, Guid? personId, DateOnly? fromDate, DateOnly? toDate, InstitutionDesignation institutionDesignation)
    {
        InstitutionId = institutionId;
        SeqNo = seqNo;
        PersonId = personId;
        FromDate = fromDate;
        ToDate = toDate;
        InstitutionDesignation = institutionDesignation;

    }
#pragma warning disable CS8618
    protected BaseInstitutionContactPerson() { }
}
