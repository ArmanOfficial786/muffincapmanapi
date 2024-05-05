namespace Common.Application.Commands.LookupCommands.DocumentTypeCommand.DeleteDocumentType;
public record DeleteDocumntTypeCommand(Guid id) : IRequest<Response<string>>;
