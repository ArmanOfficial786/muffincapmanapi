

namespace OpenEnd.Domain.Entities.SIPEntities;
public class CustomerSIP:BaseDatedEntity
{
    public SchemeCustomer SchemeCustomer {  get; private set; }
    public string SIPRegistrationNumber { get; private set; }
    public DateOnly StartDate { get; private set; }
    public DateOnly EndDate { get; private set; }
    
    public SIPType SIPType { get; private set; }
    public CustomerSIP(SchemeCustomer schemeCustomer,string sipRegNo,DateOnly StartDate, DateOnly EndDate,SIPType SIPType)
        
    {
        SchemeCustomer = schemeCustomer;
        SIPRegistrationNumber = sipRegNo;
        this.StartDate = StartDate;
        this.SIPType = SIPType;
        this.EndDate = EndDate;
    }

#pragma warning disable CS8618 
    private CustomerSIP() { }


}
