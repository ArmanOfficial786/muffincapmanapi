using System.Text.Json.Serialization;
using Shared.Domain.Enums;

namespace Onboarding.Application.ViewModels.Institution;
public class DirtyInstitutionAddressViewModel
{
     public Guid AddressId { get; init; }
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
    public DirtyInstitutionAddressViewModel(Guid id,AddressType addressType, int countryId, 
                                int provinceId,  string stateName,
                                string city, int municipalityId, 
                                int wardNo, string addressLine1, string addressLine2)
    {
        AddressId = id;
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

    public class Mapping:Profile
    {
        public  Mapping()
        {
            CreateMap<DirtyInstitutionAddress, DirtyInstitutionAddressViewModel>();
            
        }
    }

}
