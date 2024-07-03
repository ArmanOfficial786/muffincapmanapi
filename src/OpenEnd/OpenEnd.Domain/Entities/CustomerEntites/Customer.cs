namespace OpenEnd.Domain.Entities.CustomerEntites;
public class Customer : BaseEntity
{
    public Person? Person { get; private set; }
    public Institution? Institution { get; private set; }
    public UserRegistration? UserRegistration { get; private set; }

    private readonly List<SchemeCustomer> _schemes = new();
    public IReadOnlyCollection<SchemeCustomer> Schemes => _schemes.AsReadOnly();

    public Company Company { get; private set; }

    public Customer(Person? person, Institution? institution, UserRegistration? userRegistration, Company company)
    {
        Person = person;
        Institution = institution;
        UserRegistration = userRegistration;
        Company = company;

    }

    public void AddSchemeCustomer(SchemeCustomer schemeCustomer)
    {
        _schemes.Add(schemeCustomer);
    }
#pragma warning disable CS8618
    public Customer() { }
}
