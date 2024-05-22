using MutualFund.Application.ViewModals.MutualScheme;

namespace MutualFund.Application.Queries.SchemeParameterQueries.GeSchemeParameterById;
public record GetSchemeParameterByIdQuery(Guid Id) : IRequest<Response<SchemeParameterViewModel>>;
