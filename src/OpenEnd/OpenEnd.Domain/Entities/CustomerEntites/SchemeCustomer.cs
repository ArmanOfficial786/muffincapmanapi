//namespace OpenEnd.Domain.Entities.CustomerEntites;
//public class SchemeCustomer : AuditableEntity
//{

//    public Scheme Scheme { get; private set; }
//    public decimal TotalUnits { get; private set; }
//    public bool IsDREP { get; private set; }

//    public Guid CustomerId { get; private set; }
//    private readonly List<CustomerSIP> _customerSIPs = new();

//    public IReadOnlyCollection<CustomerSIP> CutomerSIPs => _customerSIPs.AsReadOnly();
//    public SchemeCustomer(
//                          Scheme scheme,
//                          decimal TotalUnits,                          
//                          bool IsDREP,
//                          Guid customerId)
//    {

//        Scheme = scheme;
//        this.TotalUnits = TotalUnits;
//        this.IsDREP = IsDREP;
//        CustomerId = customerId;
//    }
//#pragma warning disable CS8618

//    private SchemeCustomer() { }


//    public void AddCustomerSIP(CustomerSIP customerSIP)
//    {
//        _customerSIPs.Add(customerSIP);
//    }
//}
namespace OpenEnd.Domain.Entities.CustomerEntites;

    public class SchemeCustomer : AuditableEntity
    {
        public Scheme Scheme { get; private set; }
        public decimal TotalUnits { get; private set; }
        public bool IsDREP { get; private set; }
        public Guid CustomerId { get; private set; }

        private readonly List<CustomerSIP> _customerSIPs = new();
        public IReadOnlyCollection<CustomerSIP> CustomerSIPs => _customerSIPs.AsReadOnly();

        public SchemeCustomer(Scheme scheme, decimal totalUnits, bool isDREP, Guid customerId)
        {
            Scheme = scheme;
            TotalUnits = totalUnits;
            IsDREP = isDREP;
            CustomerId = customerId;
        }

#pragma warning disable CS8618
        private SchemeCustomer() { }
#pragma warning restore CS8618

        public void AddCustomerSIP(CustomerSIP customerSIP)
        {
            _customerSIPs.Add(customerSIP);
        }
    }


