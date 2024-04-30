
using System.ComponentModel.DataAnnotations.Schema;

namespace OpenEnd.Domain.Entities.SIPEntities;
public class CustomerSIPParameters:BaseDatedEntity
{
    public CustomerSIP CustomerSIP { get; private set; }
    SIPParameter SIPParameter { get; set; }
    public string value { get; set; }

    public CustomerSIPParameters(CustomerSIP customerSIP, SIPParameter parameterType,string val)
    {
        CustomerSIP = customerSIP;
        SIPParameter = parameterType;
        value = val;
    }


#pragma warning disable CS8618
    private CustomerSIPParameters() { }
}
