using Shared.Domain.Entities.InstitutionEntities;

namespace Common.Domain.Entities.InstitutionEntities;

public class InstitutionAddress:BaseInstitutionAddress
{
   

    public virtual Country? Country { get; set; }

    public virtual Municipality? Municipality { get; set; }

    public virtual Province? Province { get; set; }


    public InstitutionAddress(Guid institutionId,
        AddressType addressTypeId,
        int countryId,
        int? provinceId,
        string? stateName,
        string? city,
        int? muncipalityId,
        int? wardNo,
        string? addressLine1,
        string? addressLine2,
        DateOnly? fromDate,
        DateOnly? toDate,
        Country country,
        Municipality municipality
        ,Province province)
        :base(institutionId, addressTypeId, countryId, provinceId, stateName, city,muncipalityId, wardNo, addressLine1, addressLine2,fromDate,toDate)
    {
        Country= country;
        Municipality= municipality;
        Province= province;
    }
}
