namespace Onboarding.Application.Commands.PersonRegistration.PersonAddressCommands.CreatePersonAddress;
public record CreatePersonAddressCommand : IRequest<Response<PersonQueryViewModel>>
{
    public long SubmissionNo { get; set; }
    public List<PersonAddressModel> Address { get; set; }

    public CreatePersonAddressCommand(long submissionNo, List<PersonAddressModel> address)
    {
        SubmissionNo = submissionNo;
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
    public int? MunicipalityId { get; set; }
    public int? WardNo { get; set; }
    public string AddressLine1 { get; set; }
    public string? AddressLine2 { get; set; }

    public PersonAddressModel(AddressType addressType, string countryCode,
                              int? provinceId, string? stateName,
                              string? city, int? municipalityId,
                              int? wardNo, string addressLine1, string? addressLine2)
    {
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
