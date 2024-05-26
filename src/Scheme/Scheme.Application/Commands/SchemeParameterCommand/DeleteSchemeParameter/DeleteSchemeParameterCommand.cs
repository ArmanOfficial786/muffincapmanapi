namespace MutualFund.Application.Commands.SchemeParameterCommand.DeleteSchemeParameter;
public record DeleteSchemeParameterCommand(Guid Id) : IRequest<Response<string>>;
