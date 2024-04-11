namespace Onboarding.Domain.Entities.PersonEntities;

public class DirtyPersonBankAccount : BasePersonBankAccount
{


    public virtual DirtyPerson Person { get; set; }

    public DirtyPersonBankAccount(int id, Guid personId, int bankId, string accountNumber, DirtyPerson person) : base(id, personId, bankId, accountNumber)
    {

        Person = person;
    }
}
