namespace Common.Application.Commands.LookupCommands.RelationTypeCommand.DeleteRelationType;
public record DeleteRelationTypeCommand(Guid id) : IRequest<Response<String>>;
