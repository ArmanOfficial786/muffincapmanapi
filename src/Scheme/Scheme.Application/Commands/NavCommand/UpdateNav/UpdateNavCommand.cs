using MutualFund.Application.ViewModels.MutualNav;

namespace MutualFund.Application.Commands.NavCommand.UpdateNav;
public record UpdateNavCommand(
    Guid Id,
    decimal NavValue,
    DateOnly NavDate,
    bool RedemptionComplete,
    bool AllocationComplete
) : IRequest<Response<NavViewModel>>;

