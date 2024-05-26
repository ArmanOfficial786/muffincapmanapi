using MutualFund.Application.ViewModels.MutualScheme;

namespace MutualFund.Application.Commands.SchemeParameterCommand.UpdateSchemeParameter;
public record UpdateSchemeParameterCommand(
    Guid Id,
    string ParameterName,
    string ParameterValue
) : IRequest<Response<SchemeParameterViewModel>>;
