using MutualFund.Application.ViewModels.SchemeViewModels;

namespace MutualFund.Application.Queries.SchemeQueries.GetAllScheme;
public record GetAllSchemeQuery : IRequest<Response<List<SchemeViewModel>>>;

