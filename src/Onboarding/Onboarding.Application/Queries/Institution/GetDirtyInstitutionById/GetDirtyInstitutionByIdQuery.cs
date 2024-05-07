namespace Onboarding.Application.Queries.Institution.GetDirtyInstitutionById;
public record GetDirtyInstitutionByIdQuery(Guid id) : IRequest<Response<InstitutionViewModel>>;
