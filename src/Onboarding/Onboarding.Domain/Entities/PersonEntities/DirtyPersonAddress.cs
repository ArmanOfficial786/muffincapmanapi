namespace Onboarding.Domain.Entities.PersonEntities;

public class DirtyPersonAddress : BaseAddress
{
    public DirtyPersonAddress(
        AddressType addressType,
        Country country,
        Province? province,
        string? stateName,
        string? city,
        Municipality? municipality,
        int? wardNo,
        string addressLine1,
        string? addressLine2
    )
    : base(addressType, country, province, stateName, city, municipality, wardNo, addressLine1, addressLine2)
    {
    }

#pragma warning disable CS8618
    private DirtyPersonAddress() { }

    public void updatePersonAddress(
      AddressType addressType,
      Country country,
      Province? province,
      string? stateName,
      string? city,
      Municipality? municipality,
      int? wardNo,
      string addressLine1,
      string? addressLine2
  )
    {
        AddressType = addressType;
        Country = country;
        Province = province;
        StateName = stateName;
        City = city;
        Municipality = municipality;
        WardNo = wardNo;
        AddressLine1 = addressLine1;
        AddressLine2 = addressLine2;
    }
}
