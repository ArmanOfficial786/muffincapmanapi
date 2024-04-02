namespace Common.Domain.Entities.PersonEntities;

public class PersonBankAccount:AuditableEntity
{
    public int BankAccoutId { get; set; }

    public Guid PersonId { get; set; }

    public int BankId { get; set; }

    public string AccountNumber { get; set; }  

    public virtual Person Person { get; set; }  

    public PersonBankAccount(int id, Guid personId, int bankId, string accountNumber, Person person) 
    {
        BankAccoutId = id; 
        PersonId = personId; 
        BankId = bankId; 
        AccountNumber = accountNumber; 
        Person = person;
    }
}
