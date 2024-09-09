using Shared.Domain.Enums;

namespace Common.Application.ViewModel;
public record KYCAddressViewModel
{
    public Guid? Id { get; init; }
    public AddressType AddressType { get; init; }
    public string CountryCode { get; init; }
    public int? ProvinceId { get; init; }
    public string? StateName { get; init; }
    public string? City { get; init; }
    public int? MunicipalityId { get; init; }
    public int? WardNo { get; init; }
    public string AddressLine1 { get; init; }
    public string? AddressLine2 { get; init; }

    public KYCAddressViewModel(
        Guid? id,
        AddressType addressType,
        string countryCode,
        int? provinceId,
        string? stateName,
        string? city,
        int? municipalityId,
        int? wardNo,
        string addressLine1,
        string? addressLine2
    )
    {
        Id = id;
        AddressType = addressType;
        CountryCode = countryCode;
        ProvinceId = provinceId;
        StateName = stateName;
        City = city;
        MunicipalityId = municipalityId;
        WardNo = wardNo;
        AddressLine1 = addressLine1;
        AddressLine2 = addressLine2;
    }
}
