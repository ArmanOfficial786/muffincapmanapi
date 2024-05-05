namespace Common.Application.Commands.LookupCommands.OccupationTypeCommand.DeleteOccupationType;
public record DeleteOccupationTypeCommand(Guid id) : IRequest<Response<string>>;
