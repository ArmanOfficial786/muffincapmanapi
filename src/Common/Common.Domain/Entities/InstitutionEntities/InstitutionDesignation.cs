using Common.Domain.Enums;

namespace Common.Domain.Entities.InstitutionEntities;

public class InstitutionDesignation
{
    public int Id { get; set; }

    public string? NameEng { get; set; }

    public string? NameAlt { get; set; }

    public Status Status { get; set; }  

    public virtual ICollection<InstitutionContactPersonInfo> InstitutionContactPersonInfos { get; set; }  



    public InstitutionDesignation(int id, string? nameEng, string? nameAlt, Status status, ICollection<InstitutionContactPersonInfo> institutionContactPersonInfos)
    {
        Id = id;
        NameEng = nameEng;
        NameAlt = nameAlt;
        Status = status;
        InstitutionContactPersonInfos = institutionContactPersonInfos;
    }
}
