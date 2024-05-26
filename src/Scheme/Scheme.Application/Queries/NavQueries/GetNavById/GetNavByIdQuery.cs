using MutualFund.Application.ViewModels.MutualNav;

namespace MutualFund.Application.Queries.NavQueries.GetNavById;
public record GetNavByIdQuery(Guid Id) : IRequest<Response<NavViewModel>>;
