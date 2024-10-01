namespace Shared.Application.ViewModels.QueryViewModels;

public record AddressQueryViewModel
{
    public Guid Id { get; set; }

    [JsonConverter(typeof(JsonStringEnumConverter))]
    public AddressType AddressType { get; set; }
    public int CountryId { get; set; }
    public int ProvinceId { get; set; }
    public string StateName { get; set; }
    public string City { get; set; }
    public int DistrictId { get; set; }
    public int MunicipalityId { get; set; }
    public int WardId { get; set; }
    public string AddressLine1 { get; set; }
    public string AddressLine2 { get; set; }

    public AddressQueryViewModel()
    {
        StateName = string.Empty;
        City = string.Empty;
        AddressLine1 = string.Empty;
        AddressLine2 = string.Empty;
    }

    public AddressQueryViewModel(
        Guid id,
        AddressType addressType,
        int countryId,
        int provinceId,
        string stateName,
        string city,
        int municipalityId,
        int wardId,
        string addressLine1,
        string addressLine2
    )
    {
        Id = id;
        AddressType = addressType;
        CountryId = countryId;
        ProvinceId = provinceId;
        StateName = stateName;
        City = city;
        MunicipalityId = municipalityId;
        WardId = wardId;
        AddressLine1 = addressLine1;
        AddressLine2 = addressLine2;
    }

    public class Mapping : Profile
    {
        public Mapping()
        {
            _ = CreateMap<DirtyInstitutionAddress, AddressQueryViewModel>();
            _ = CreateMap<DirtyPersonAddress, AddressQueryViewModel>();
            _ = CreateMap<PersonAddress, AddressQueryViewModel>();
            _ = CreateMap<InstitutionAddress, AddressQueryViewModel>();
        }
    }
}
