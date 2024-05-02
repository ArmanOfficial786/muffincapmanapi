
namespace MutualFund.Application.Queries.SchemeQueries.GetSchemeById;
public record GetSchemeByIdQuery(int Id) : IRequest<Response<SchemeViewModal>>;
