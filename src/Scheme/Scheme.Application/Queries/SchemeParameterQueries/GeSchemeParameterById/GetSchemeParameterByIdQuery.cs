using MutualFund.Application.ViewModels.MutualScheme;

namespace MutualFund.Application.Queries.SchemeParameterQueries.GeSchemeParameterById;
public record GetSchemeParameterByIdQuery(Guid Id) : IRequest<Response<SchemeParameterViewModel>>;
