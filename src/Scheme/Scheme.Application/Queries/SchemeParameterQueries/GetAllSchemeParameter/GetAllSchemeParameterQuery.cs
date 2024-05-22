
using MutualFund.Application.ViewModals.MutualScheme;

namespace MutualFund.Application.Queries.SchemeParameterCommand.GetAllSchemeParameter;

public record GetAllSchemeParameterQuery : IRequest<Response<List<SchemeParameterViewModel>>>;
 
