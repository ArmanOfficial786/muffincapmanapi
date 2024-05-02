using Shared.Application.ViewModel.CommandViewModels.InstitutionViewModels;

namespace Onboarding.Application.Queries.Institution.GetInstitution;
public record GetDirtyInstitutionQuery:IRequest<Response<List<InstitutionViewModel>>>;
