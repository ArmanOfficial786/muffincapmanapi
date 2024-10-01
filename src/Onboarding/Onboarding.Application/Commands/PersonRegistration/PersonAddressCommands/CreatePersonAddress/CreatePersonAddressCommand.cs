namespace Onboarding.Application.Commands.PersonRegistration.PersonAddressCommands.CreatePersonAddress;

public record CreatePersonAddressCommand : IRequest<Response<PersonQueryViewModel>>
{
    public Guid Id { get; set; }
    public List<PersonAddressModel> Address { get; set; }

    public CreatePersonAddressCommand(Guid id, List<PersonAddressModel> address)
    {
        Id = id;
        Address = address;
    }
}

public class PersonAddressModel
{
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

    public PersonAddressModel(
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
