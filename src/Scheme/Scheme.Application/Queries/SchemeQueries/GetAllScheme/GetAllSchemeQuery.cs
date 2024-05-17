using MutualFund.Application.ViewModals.SchemeViewModels;

namespace MutualFund.Application.Queries.SchemeQueries.GetAllScheme;
public record GetAllSchemeQuery : IRequest<Response<List<SchemeViewModal>>>;

