namespace OpenEnd.Domain.Entities.SIPEntities;
//public class CustomerSIPParameters : BaseDatedEntity
//{

    ////    public CustomerSIP CustomerSIP { get; private set; }
    ////    public SIPParameter SIPParameter { get; set; }
    ////    public string Value { get; set; }

    ////    public CustomerSIPParameters(CustomerSIP customerSIP, SIPParameter sIPParameter, string value)
    ////    {
    ////        CustomerSIP = customerSIP;
    ////        SIPParameter = sIPParameter;
    ////        Value = value;
    ////    }


    ////#pragma warning disable CS8618
    ////    private CustomerSIPParameters() { }
    ///
    public class CustomerSIPParameters : BaseDatedEntity
    {
        public Guid CustomerSIPId { get; private set; } 
        public CustomerSIP CustomerSIP { get; private set; }
        public SIPParameter SIPParameter { get; set; }
        public string Value { get; set; }

        public CustomerSIPParameters(CustomerSIP customerSIP, SIPParameter sIPParameter, string value)
        {
            CustomerSIP = customerSIP;
            CustomerSIPId = customerSIP.Id; 
            SIPParameter = sIPParameter;
            Value = value;
        }

#pragma warning disable CS8618
        private CustomerSIPParameters() { }
    }


