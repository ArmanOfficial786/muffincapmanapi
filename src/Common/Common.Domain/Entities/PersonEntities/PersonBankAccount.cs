namespace Common.Domain.Entities.PersonEntities;

public class PersonBankAccount
{
    public int Id { get; set; }

    public Guid PersonId { get; set; }

    public int BankId { get; set; }

    public string AccountNumber { get; set; }  

    public virtual Person Person { get; set; }  

    public PersonBankAccount(int id, Guid personId, int bankId, string accountNumber, Person person) 
    {
        Id = id; 
        PersonId = personId; 
        BankId = bankId; 
        AccountNumber = accountNumber; 
        Person = person;
    }
}
