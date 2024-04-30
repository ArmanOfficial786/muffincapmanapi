using AutoMapper;

namespace Security.Application.Queries.CompanyRoleQueries.GetAllCompanyRoles;
public class GetAllCompanyRolesQueryHandler : IRequestHandler<GetAllCompanyRolesQuery, Response<List<RoleListViewModel>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ICurrentUserService _currentUserService;
    public GetAllCompanyRolesQueryHandler(IUnitOfWork unitOfWork, IMapper mapper, ICurrentUserService currentUserService)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _currentUserService = currentUserService;
    }
    public async Task<Response<List<RoleListViewModel>>> Handle(GetAllCompanyRolesQuery request, CancellationToken cancellationToken)
    {
        try
        {
            await Task.Delay(0, cancellationToken);
            var companyId = _currentUserService.CompanyId ?? throw new UnauthorizedAccessException();
            var companyRepo = _unitOfWork.Repository<Company>();
            var companyRoleRepo = _unitOfWork.Repository<CompanyRole>();

            Company company = companyRepo
                .GetAll(x => x.Id == companyId, null, x => x.RolesForAgent)
                .Single();

            var roles = company.RolesForAgent.ToList();

            for (int i = 0; i < roles.Count; i++)
            {
                roles[i] = companyRoleRepo.GetAll(x => x.Id == roles[i].Id && x.ToDate == null, null, x => x.Role).Single();
            }
            return Response<List<RoleListViewModel>>.SuccessResponse(_mapper.Map<List<RoleListViewModel>>(roles));
        }
        catch (Exception ex)
        {
            return Response<List<RoleListViewModel>>.FailureResponse(Errors.Exception(ex));
        }
    }
}
