namespace Shared.Domain.Entities.InstitutionEntities;

public abstract class BaseInstitutionAddress(Guid institutionId,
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
        DateOnly? toDate)
{
    public Guid InstitutionId { get; set; } = institutionId;

    public AddressType AddressTypeId { get; set; } = addressTypeId;

    public int CountryId { get; set; } = countryId;

    public int? ProvinceId { get; set; } = provinceId;

    public string? StateName { get; set; } = stateName;

    public string? City { get; set; } = city;

    public int? MuncipalityId { get; set; } = muncipalityId;

    public int? WardNo { get; set; } = wardNo;

    public string? AddressLine1 { get; set; } = addressLine1;

    public string? AddressLine2 { get; set; } = addressLine2;

    public DateOnly? FromDate { get; set; } = fromDate;

    public DateOnly? ToDate { get; set; } = toDate;


}
