namespace Onboarding.Domain.Entities.PersonEntities;

public class DirtyPersonAddress : BasePersonAddress
{

    public virtual Country Country { get; set; }

    public virtual Municipality? Muncipality { get; set; }

    public virtual DirtyPerson Person { get; set; }

    public virtual Province? Province { get; set; }
    public DirtyPersonAddress(Guid personId, AddressType addressTypeId, int countryId, int? provinceId, string? stateName, string? city, int? muncipalityId, int? wardNo, string? addressLine1, string? addressLine2, Country country, DirtyPerson person, Province? province, Municipality? muncipality)

    : base(personId, addressTypeId, countryId, provinceId, stateName, city, muncipalityId, wardNo, addressLine1, addressLine2)
    {

        Country = country;
        Person = person;
        Province = province;
        Muncipality = muncipality;
    }
}
