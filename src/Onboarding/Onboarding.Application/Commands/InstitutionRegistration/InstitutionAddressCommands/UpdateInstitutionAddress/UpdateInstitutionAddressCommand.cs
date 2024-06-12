namespace Onboarding.Application.Commands.InstitutionRegistration.InstitutionAddressCommands.UpdateInstitutionAddress;
public class UpdateInstitutionAddressCommand : IRequest<Response<InstitutionQueryViewModel>>
{

    public long SubmissionNo { get; set; }
    public List<UpdateInstitutionAddressModel> Address { get; set; } = new();

    public UpdateInstitutionAddressCommand(long submissionNo)
    {
        SubmissionNo = submissionNo;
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
    public int? MunicipalityId { get; set; }
    public int? WardNo { get; set; }
    public string AddressLine1 { get; set; }
    public string? AddressLine2 { get; set; }

    public UpdateInstitutionAddressModel(Guid? id, AddressType addressType, string countryCode,
                              int? provinceId, string? stateName,
                              string? city, int? municipalityId,
                              int? wardNo, string addressLine1, string? addressLine2)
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
