namespace MutualFund.Application.Commands.NavCommand.DeleteNav;
public record DeleteNavCommand(Guid Id) : IRequest<Response<string>>;

