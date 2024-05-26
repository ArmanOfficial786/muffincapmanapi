using MutualFund.Application.ViewModels.MutualNav;

namespace MutualFund.Application.Commands.NavCommand.CreateNav;
public record CreateNavCommand(
    Guid SchemeId,
    decimal NavValue,
    DateOnly NavDate,
    bool RedemptionComplete,
    bool AllocationComplete
) : IRequest<Response<NavViewModel>>;
