using Shared.Domain.Entities.CommonEntities;

namespace Onboarding.Domain.Entities.PersonEntities;

public class DirtyPersonBankAccount : BasePersonBankAccount
{


    public virtual DirtyPerson Person { get; set; }

    public DirtyPersonBankAccount( Bank bank, string accountNumber, DirtyPerson person) : base(bank, accountNumber)
    {

        Person = person;
    }
#pragma warning disable CS8618
    private DirtyPersonBankAccount() { }
}
