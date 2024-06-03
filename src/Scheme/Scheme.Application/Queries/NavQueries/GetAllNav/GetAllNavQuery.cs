using MutualFund.Application.ViewModels.MutualNav;

namespace MutualFund.Application.Queries.NavQueries.GetAllNav;
public record GetAllNavQuery : IRequest<Response<List<NavViewModel>>>;

