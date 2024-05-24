
using MutualFund.Application.ViewModals.SchemeViewModels;

namespace MutualFund.Application.Queries.SchemeQueries.GetSchemeById;
public record GetSchemeByIdQuery(Guid Id) : IRequest<Response<SchemeViewModal>>;
