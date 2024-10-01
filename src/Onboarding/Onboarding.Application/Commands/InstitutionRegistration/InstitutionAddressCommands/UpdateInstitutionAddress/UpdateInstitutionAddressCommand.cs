namespace Onboarding.Application.Commands.InstitutionRegistration.InstitutionAddressCommands.UpdateInstitutionAddress;

public class UpdateInstitutionAddressCommand : IRequest<Response<InstitutionQueryViewModel>>
{
    public Guid Id { get; set; }
    public List<UpdateInstitutionAddressModel> Address { get; set; } = [];

    public UpdateInstitutionAddressCommand(Guid id)
    {
        Id = id;
    }
}

public class UpdateInstitutionAddressModel
{
    public Guid? Id { get; set; }

    [JsonConverter(typeof(JsonStringEnumConverter))]
    public AddressType AddressType { get; set; }
    public string CountryCode { get; set; }
    public int? ProvinceId { get; set; }
    public string? StateName { get; set; }
    public string? City { get; set; }
    public int? DistrictId { get; set; }
    public int? MunicipalityId { get; set; }
    public int? WardId { get; set; }
    public string AddressLine1 { get; set; }
    public string? AddressLine2 { get; set; }

    public UpdateInstitutionAddressModel(
        Guid? id,
        AddressType addressType,
        string countryCode,
        int? provinceId,
        string? stateName,
        string? city,
        int? districtId,
        int? municipalityId,
        int? wardId,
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
        DistrictId = districtId;
        MunicipalityId = municipalityId;
        WardId = wardId;
        AddressLine1 = addressLine1;
        AddressLine2 = addressLine2;
    }
}
