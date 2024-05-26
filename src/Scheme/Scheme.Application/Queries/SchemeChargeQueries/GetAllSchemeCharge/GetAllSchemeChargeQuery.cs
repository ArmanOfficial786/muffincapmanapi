using MutualFund.Application.ViewModels.MutualScheme;

namespace MutualFund.Application.Queries.SchemeChargeQueries.GetAllSchemeCharge;

public record GetAllSchemeChargeQuery : IRequest<Response<List<SchemeChargeViewModel>>>;

