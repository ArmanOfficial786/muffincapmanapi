using Shared.Domain.Entities.CommonEntities;

namespace Onboarding.Application.Commands.Institution.DirtyInstitutionAddressCommands.CreateDirtyInstitution;
public class CreateDirtyInstitutionAddressCommand:IRequest<Response<DirtyInstitutionAddressViewModel>>
{

    public AddressType AddressType { get; set; }
    public int CountryId { get; set; } 
    public int ProvinceId { get; set; } 
    public string StateName { get; set; } 
    public string City { get; set; }
    public int MunicipalityId { get; set; } 
    public int? WardNo { get; set; } 
    public string AddressLine1 { get; set; } 
    public string? AddressLine2 { get; set; }
     
        public CreateDirtyInstitutionAddressCommand(
        AddressType addressType, 
        string stateName,
        string city, 
        int? wardNo,
        string addressLine1,
        string? addressLine2
    )
    {
        AddressType = addressType; 
        StateName = stateName;
        City = city; 
        WardNo = wardNo;
        AddressLine1 = addressLine1;
        AddressLine2 = addressLine2;
    }

}
