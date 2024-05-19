using Shared.Application.ViewModel.CommonViewModels;

namespace Common.Application.Queries.Lookup.InstitutionDesignationQueries.GetInstitutionDesignationById;
public record GetInstitutionDesignationByIdQuery(Guid id) : IRequest<Response<List<InstitutionDesignationViewModel>>>;

