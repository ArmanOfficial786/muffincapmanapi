namespace Common.Domain.Entities.PersonEntities;

public class DirtyPersonBankAccount : PersonBankAccount
{

    public DirtyPersonBankAccount(int id, Guid personId, int bankId, string accountNumber, Person person) : base(id, personId, bankId, accountNumber, person)
    {
    }
}

