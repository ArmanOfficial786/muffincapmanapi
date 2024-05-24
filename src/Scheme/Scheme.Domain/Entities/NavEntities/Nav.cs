using Security.Domain.Entities.BaseEntities;

namespace MutualFund.Domain.Entities.NavEntities;
public class Nav : AuditableEntity
{

    public decimal NavValue { get; set; }
    public DateOnly NavDate { get; set; }

    public bool RedemptionComplete { get; set; }
    public bool AllocationComplete { get; set; }
    public Nav(decimal navValue,
               DateOnly navDate,
               bool redemptionComplete,
               bool allocationComplete)
    {
        NavValue = navValue;
        NavDate = navDate;
        RedemptionComplete = redemptionComplete;
        AllocationComplete = allocationComplete;
    }
#pragma warning disable CS8618

    private Nav() { }

    public void updateNav(decimal navValue,
               DateOnly navDate,
               bool redemptionComplete,
               bool allocationComplete)
    {
        NavValue = navValue;
        NavDate = navDate;
        RedemptionComplete = redemptionComplete;
        AllocationComplete = allocationComplete;
    }

}
