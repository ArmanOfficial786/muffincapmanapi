using MutualFund.Application.ViewModels.MutualScheme;

namespace MutualFund.Application.Commands.SchemeParameterCommand.CreateSchemeParameter;
public record CreateSchemeParameterCommand(
    Guid schemeId,
    string ParameterName,
    string ParameterValue
) : IRequest<Response<SchemeParameterViewModel>>;

