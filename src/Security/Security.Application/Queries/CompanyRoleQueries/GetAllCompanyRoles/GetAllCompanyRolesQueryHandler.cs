using AutoMapper;
using AutoMapper.QueryableExtensions;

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

            CompanyWithRolesViewModel company = companyRepo
                .GetAll(x => x.Id == companyId, null, x => x.RolesForAgent)
                .ProjectTo<CompanyWithRolesViewModel>(_mapper.ConfigurationProvider)
                .Single();
            return Response<List<RoleListViewModel>>.SuccessResponse(company.RolesForAgent.Where(x => x.ToDate == null).ToList());
        }
        catch (Exception ex)
        {
            return Response<List<RoleListViewModel>>.FailureResponse(Errors.Exception(ex));
        }
    }
}
