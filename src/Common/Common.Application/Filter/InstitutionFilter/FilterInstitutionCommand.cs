using Shared.Application.ViewModel.QueryViewModels.InstitutionViewModels;

namespace Common.Application.Filter.InstitutionFilter;
public record FilterInstitutionCommand : FilterDTO, IRequest<Response<List<InstitutionQueryViewModel>>>;
