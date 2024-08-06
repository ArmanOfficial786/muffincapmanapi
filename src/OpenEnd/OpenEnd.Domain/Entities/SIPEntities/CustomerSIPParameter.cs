using System.ComponentModel.DataAnnotations;

namespace OpenEnd.Domain.Entities.SIPEntities;
public class CustomerSIPParameter : BaseDatedEntity
{
    public SIPParameter SIPParameter { get; set; }
    [MaxLength(1000)]
    public string Value { get; set; }
    public CustomerSIPParameter(SIPParameter sIPParameter, string value)
    {
        SIPParameter = sIPParameter;
        Value = value;
    }
#pragma warning disable CS8618
    private CustomerSIPParameter() { }
}


