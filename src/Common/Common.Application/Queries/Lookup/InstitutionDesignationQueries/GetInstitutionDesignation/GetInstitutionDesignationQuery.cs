using Shared.Application.ViewModel.CommonViewModels;

namespace Common.Application.Queries.Lookup.InstitutionDesignationQueries.GetInstitutionDesignation;

public record GetInstitutionDesignationQuery : IRequest<Response<List<InstitutionDesignationViewModel>>>;
