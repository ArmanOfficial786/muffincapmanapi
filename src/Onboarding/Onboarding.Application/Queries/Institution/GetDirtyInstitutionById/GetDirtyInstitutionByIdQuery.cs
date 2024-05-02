using Shared.Application.ViewModel.CommandViewModels.InstitutionViewModels;

namespace Onboarding.Application.Queries.Institution.GetDirtyInstitutionById;
public record GetDirtyInstitutionByIdQuery(Guid id):IRequest<Response<InstitutionViewModel>>;
