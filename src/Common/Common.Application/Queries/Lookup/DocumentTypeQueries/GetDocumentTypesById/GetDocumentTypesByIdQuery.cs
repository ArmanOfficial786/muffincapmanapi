namespace Common.Application.Queries.Lookup.DocumentTypeQueries.GetDocumentTypesById;
public record GetDocumentTypesByIdQuery(Guid id) : IRequest<Response<List<DocumentTypeViewModel>>>;

