using MutualFund.Application.ViewModels.SchemeViewModels;

namespace MutualFund.Application.Queries.SchemeQueries.GetSchemeById;
public record GetSchemeByIdQuery(Guid Id) : IRequest<Response<SchemeViewModel>>;
