namespace OpenEnd.Domain.Entities.CustomerEntites;
public class Customer : BaseEntity
{
    public Person? Person { get; private set; }
    public Institution? Institution { get; private set; }
    public UserRegistration? UserRegistration { get; private set; }
    private readonly List<SchemeCustomer> _schemes = [];
    public IReadOnlyCollection<SchemeCustomer> Schemes => _schemes.AsReadOnly();
    public Company Company { get; private set; }
    public Customer(Person? person, Institution? institution, UserRegistration? userRegistration, Company company)
    {
        Person = person;
        Institution = institution;
        UserRegistration = userRegistration;
        Company = company;

    }
    public SchemeCustomer AddScheme(Scheme scheme)
    {
        var schemeCustomer = new SchemeCustomer(scheme, this);
        _schemes.Add(schemeCustomer);
        return schemeCustomer;
    }
#pragma warning disable CS8618
    public Customer() { }
}
