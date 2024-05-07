using Shared.Application.ViewModel.CommonViewModels;

namespace Common.Application.Queries.Lookup.DocumentTypeQueries.GetDocumentType;

public record GetDocumentTypesQuery : IRequest<Response<List<LookupViewModel>>>;
