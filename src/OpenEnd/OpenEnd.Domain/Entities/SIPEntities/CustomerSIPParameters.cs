using System.ComponentModel.DataAnnotations;

namespace OpenEnd.Domain.Entities.SIPEntities;
public class CustomerSIPParameters : BaseDatedEntity
{
    public SIPParameter SIPParameter { get; set; }
    [MaxLength(1000)]
    public string Value { get; set; }
    public CustomerSIPParameters(SIPParameter sIPParameter, string value)
    {
        SIPParameter = sIPParameter;
        Value = value;
    }
#pragma warning disable CS8618
    private CustomerSIPParameters() { }
}


