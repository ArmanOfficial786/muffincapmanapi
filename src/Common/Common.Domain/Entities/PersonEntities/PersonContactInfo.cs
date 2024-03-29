using Common.Domain.Enums;

namespace Common.Domain.Entities.PersonEntities;

public class PersonContactInfo
{
    public int PersonContactId { get; set; }

    public Guid PersonId { get; set; }

    public ContactType ContactType { get; set; }

    public string? ContactValue { get; set; }

    public int CountryId { get; set; }
}
