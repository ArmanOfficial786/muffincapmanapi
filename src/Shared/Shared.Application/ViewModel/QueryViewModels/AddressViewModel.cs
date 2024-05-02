namespace Shared.Application.ViewModel.QueryViewModels;
public record AddressViewModel
{
    public Guid Id { get; init; }
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public AddressType AddressType { get; init; }
    public int CountryId { get; init; }
    public int ProvinceId { get; init; }
    public string StateName { get; init; }
    public string City { get; init; }
    public int MunicipalityId { get; init; }
    public int WardNo { get; init; }
    public string AddressLine1 { get; init; }
    public string AddressLine2 { get; init; }
    public AddressViewModel(Guid id, AddressType addressType, int countryId,
                                int provinceId, string stateName,
                                string city, int municipalityId,
                                int wardNo, string addressLine1, string addressLine2)
    {
        Id = id;
        AddressType = addressType;
        CountryId = countryId;
        ProvinceId = provinceId;
        StateName = stateName;
        City = city;
        MunicipalityId = municipalityId;
        WardNo = wardNo;
        AddressLine1 = addressLine1;
        AddressLine2 = addressLine2;
    }

    public class Mapping : Profile
    {
        public Mapping()
        {
            CreateMap<DirtyInstitutionAddress, AddressViewModel>();
            CreateMap<DirtyPersonAddress, AddressViewModel>();

        }
    }

}
