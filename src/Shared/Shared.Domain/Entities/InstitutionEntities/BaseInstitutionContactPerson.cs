using Shared.Domain.Entities.CommonEntities;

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
}
