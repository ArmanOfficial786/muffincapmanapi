namespace Common.Domain.Entities.PersonEntities;

public class PersonAddress : BasePersonAddress
{

    public virtual Country Country { get; set; }

    public virtual Municipality? Muncipality { get; set; }

    public virtual Person Person { get; set; }

    public virtual Province? Province { get; set; }
    public PersonAddress(Guid personId, AddressType addressTypeId, int countryId, int? provinceId, string? stateName, string? city, int? muncipalityId, int? wardNo, string? addressLine1, string? addressLine2, Country country, Person person, Province? province, Municipality? muncipality)

    : base(personId, addressTypeId, countryId, provinceId, stateName, city, muncipalityId, wardNo, addressLine1, addressLine2)
    {

        Country = country;
        Person = person;
        Province = province;
        Muncipality = muncipality;
    }
#pragma warning disable CS8618
    private PersonAddress(){ }
}
