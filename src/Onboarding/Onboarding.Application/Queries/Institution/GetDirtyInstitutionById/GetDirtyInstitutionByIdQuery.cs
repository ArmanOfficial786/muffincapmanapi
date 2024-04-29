using Onboarding.Application.ViewModels.Institution;

namespace Onboarding.Application.Queries.Institution.GetDirtyInstitutionById;
public record GetDirtyInstitutionByIdQuery(Guid id):IRequest<Response<DirtyInstitutionViewModel>>;
