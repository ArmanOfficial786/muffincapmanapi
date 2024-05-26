using MutualFund.Application.ViewModels.MutualScheme;

namespace MutualFund.Application.Queries.SchemeParameterQueries.GetAllSchemeParameter;

public record GetAllSchemeParameterQuery : IRequest<Response<List<SchemeParameterViewModel>>>;

