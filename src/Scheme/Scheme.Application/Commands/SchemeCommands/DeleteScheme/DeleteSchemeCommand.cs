 
namespace MutualFund.Application.Commands.SchemeCommands.DeleteScheme;
public record DeleteSchemeCommand(Guid Id) : IRequest<Response<string>>;
