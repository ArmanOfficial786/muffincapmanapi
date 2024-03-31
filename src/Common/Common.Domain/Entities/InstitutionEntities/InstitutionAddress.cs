using Common.Domain.Entities.AddressEntities;
using Common.Domain.Enums;

namespace Common.Domain.Entities.InstitutionEntities;

public class InstitutionAddress
{ 
    public Guid InstitutionId { get; set; }

    public AddressType AddressTypeId { get; set; }

    public int CountryId { get; set; }

    public int? ProvinceId { get; set; }

    public string? StateName { get; set; }

    public string? City { get; set; }

    public int? MuncipalityId { get; set; }

    public int? WardNo { get; set; }

    public string? AddressLine1 { get; set; }

    public string? AddressLine2 { get; set; }

    public DateOnly? FromDate { get; set; }

    public DateOnly? ToDate { get; set; }

    public virtual Country Country { get; set; }  

    public virtual Municipality? Muncipality { get; set; }

    public virtual Province? Province { get; set; }


    public InstitutionAddress(Guid institutionId, AddressType addressTypeId, int countryId, int? provinceId, string? stateName, string? city, int? muncipalityId, int? wardNo, string? addressLine1, string? addressLine2, DateOnly? fromDate, DateOnly? toDate, Country country, Municipality? muncipality, Province? province)
    {
        InstitutionId = institutionId;
        AddressTypeId = addressTypeId;
        CountryId = countryId;
        ProvinceId = provinceId;
        StateName = stateName;
        City = city;
        MuncipalityId = muncipalityId;
        WardNo = wardNo;
        AddressLine1 = addressLine1;
        AddressLine2 = addressLine2;
        FromDate = fromDate;
        ToDate = toDate;
        Country = country;
        Muncipality = muncipality;
        Province = province;
    }
}
