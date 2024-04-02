using Common.Domain.Enums;

namespace Common.Domain.Entities.InstitutionEntities;

public class DirtyInstitutionDesignation:InstitutionDesignation
{  
    public DirtyInstitutionDesignation(int id, string? nameEng, string? nameAlt, Status status ):base (id, nameEng, nameAlt, status )
    { 
    }
}
