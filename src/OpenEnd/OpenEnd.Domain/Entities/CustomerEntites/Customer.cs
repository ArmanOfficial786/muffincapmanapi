namespace OpenEnd.Domain.Entities.CustomerEntites;
public class Customer : BaseEntity
{
    public Person? Person { get; private set; }
    public Institution? Institution { get; private set; }
    public UserRegistration? UserRegistration { get; private set; }

    private readonly List<SchemeCustomer> _schemes = new();
    public IReadOnlyCollection<SchemeCustomer> Schemes => _schemes.AsReadOnly();

    public Customer(Person? person, Institution? institution, UserRegistration? userRegistration)
    {
        Person = person;
        Institution = institution;
        UserRegistration = userRegistration;
    }

    public void AddSchemeCustomer (SchemeCustomer schemeCustomer)
    {
        _schemes.Add(schemeCustomer);
    }
    public Customer() { }
}
