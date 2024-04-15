namespace Common.Domain.Entities.PersonEntities;

public class PersonBankAccount : BasePersonBankAccount
{


    public virtual Person Person { get; set; }

    public PersonBankAccount(int id, Guid personId, int bankId, string accountNumber, Person person) : base(id, personId, bankId, accountNumber)
    {

        Person = person;
    }
#pragma warning disable CS8618
    private PersonBankAccount() { }
}
