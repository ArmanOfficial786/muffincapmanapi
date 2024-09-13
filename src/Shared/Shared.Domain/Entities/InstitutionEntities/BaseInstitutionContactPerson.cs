namespace Shared.Domain.Entities.InstitutionEntities;

public abstract class BaseInstitutionContactPerson : BaseDatedEntity
{
    public int SeqNo { get; set; }

    public InstitutionDesignation InstitutionDesignation { get; set; }

    public BaseInstitutionContactPerson(int seqNo, InstitutionDesignation institutionDesignation)
    {
        SeqNo = seqNo;
        InstitutionDesignation = institutionDesignation;
    }
#pragma warning disable CS8618
    protected BaseInstitutionContactPerson() { }

    public void UpdateInstitutionContactPerson(int seqNo, InstitutionDesignation institutionDesignation)
    {
        SeqNo = seqNo;
        InstitutionDesignation = institutionDesignation;
    }
}
