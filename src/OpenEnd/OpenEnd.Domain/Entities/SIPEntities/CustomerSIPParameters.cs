
namespace OpenEnd.Domain.Entities.SIPEntities;
public class CustomerSIPParameters:BaseDatedEntity
{
    public CustomerSIP CustomerSIP { get; private set; }
    public IntervalType IntervalType { get; private set; }

    public CustomerSIPParameters(CustomerSIP customerSIP, IntervalType intervalType)
    {
        CustomerSIP = customerSIP;
        IntervalType = intervalType;
    }


#pragma warning disable CS8618
    private CustomerSIPParameters() { }
}
