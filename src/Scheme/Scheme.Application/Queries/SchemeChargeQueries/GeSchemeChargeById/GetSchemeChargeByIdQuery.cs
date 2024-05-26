using MutualFund.Application.ViewModels.MutualScheme;

namespace MutualFund.Application.Queries.SchemeChargeQueries.GeSchemeChargeById;
public record GetSchemeChargeByIdQuery(Guid Id) : IRequest<Response<SchemeChargeViewModel>>;
