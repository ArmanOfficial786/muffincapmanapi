using Shared.Application.ViewModel.CommandViewModels;

namespace Onboarding.Application.Queries.Institution.GetInstitutionContact;
public class GetDirtyInstitutionContactQuery:IRequest<Response<List<ContactViewModel>>>;
