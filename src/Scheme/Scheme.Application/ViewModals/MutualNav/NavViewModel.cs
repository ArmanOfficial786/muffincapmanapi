using MutualFund.Domain.Entities.NavEntities;

namespace MutualFund.Application.ViewModals.MutualNav;
public class NavViewModel
{
    public Guid Id { get; set; }
    public decimal NavValue { get; set; }
    public DateOnly NavDate { get; set; }

    public bool RedemptionComplete { get; set; }
    public bool AllocationComplete { get; set; }

    public NavViewModel() { }
    public class Mapping : Profile
    {
        public Mapping()
        {
            CreateMap<Nav, NavViewModel>();
        }
    }
}
