namespace MutualFund.Domain.Entities.NavEntities;
public class Nav : BaseDatedEntity
{
    public Company Company { get; set; }
    public Scheme Scheme { get; set; }
    public decimal NavValue { get; set; }
    public DateOnly NavDate { get; set; }

    public bool RedemptionComplete { get; set; }
    public bool AllocationComplete { get; set; }
    public Nav(Company company, Scheme scheme, decimal navValue, DateOnly navDate, bool redemptionComplete, bool allocationComplete)
    {
        Company = company;
        Scheme = scheme;
        NavValue = navValue;
        NavDate = navDate;
        RedemptionComplete = redemptionComplete;
        AllocationComplete = allocationComplete;
    }
#pragma warning disable CS8618

    private Nav() { }
}
