using Shared.Domain.Entities;

namespace Onboarding.Domain.Entities.PersonEntities;

public class DirtyPersonBankAccount : BasePersonBankAccount
{


    public virtual DirtyPerson Person { get; set; }

    public DirtyPersonBankAccount( Bank bank, string accountNumber, DirtyPerson person) : base(bank, accountNumber)
    {

        Person = person;
    }
}
