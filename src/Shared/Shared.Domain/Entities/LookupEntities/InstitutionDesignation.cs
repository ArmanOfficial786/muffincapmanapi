using Shared.Domain.Enums;

namespace Shared.Domain.Entities.LookupEntities;

public class InstitutionDesignation : BaseLookup
{
    [MaxLength(1000)]
    public string? Description { get; set; }

    public InstitutionDesignation(Company company, string nameEng, string nameAlt, string description, Status? status = null) :
        base(company, nameEng, nameAlt, status)
    {
        Description = description;
    }
    private InstitutionDesignation() : base() { }
    public void updateInstitutionDes(string nameEng, string nameAlt, string description)
    {
        UpdateDetails(nameEng, nameAlt);
        Description = description;
    }
}
