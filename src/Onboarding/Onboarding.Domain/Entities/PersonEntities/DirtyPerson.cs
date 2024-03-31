using Common.Domain.Entities.PersonEntities;

namespace Onboarding.Domain.Entities.PersonEntities;

#pragma warning disable S2094
public class DirtyPerson : Person
{
    public DirtyPerson(Guid id, string? photo, string firstName, string middleName, string lastName, GenderType gender, DateOnly? dob, string? boid, ICollection<PersonContactInfo> contactInfos, ICollection<PersonBankAccount> bankAccounts, ICollection<PersonOccupation> occupations, ICollection<PersonAddress> addresses, Relative? relative) : base(id, photo, firstName, middleName, lastName, gender, dob, boid, contactInfos, bankAccounts, occupations, addresses, relative)
    {
    }
}
