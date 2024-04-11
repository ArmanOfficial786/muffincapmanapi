using Shared.Domain.Entities.InstitutionEntities;

namespace Common.Domain.Entities.InstitutionEntities;

public class Institution:BaseInstitution
{
   
    public virtual Country Country { get; set; }

    public virtual Municipality? Muncipality { get; set; }

    public virtual Province? Province { get; set; }

    public Institution(int id, string first, string boid, string? telno, string? pan, int countryId, int? provinceId, string? stateName, string? city, int? muncipalityId, int? wardNo, string? addressLine1, string? addressLine2, string? contactPerson, string contactPersonNumber, Country country, Municipality? muncipality, Province? province)
        :base(id, first, boid, telno,pan, countryId, provinceId, stateName, city, muncipalityId, wardNo, addressLine1, addressLine2,contactPerson,contactPersonNumber)
    {
       
        Country = country;
        Muncipality = muncipality;
        Province = province;
    }
}
