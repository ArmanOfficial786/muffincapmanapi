using AutoMapper;
using AutoMapper.QueryableExtensions;

namespace Security.Application.Queries.BranchRoleQueries.GetAllBranchRoles;
public class GetAllBranchRolesQueryHandler : IRequestHandler<GetAllBranchRolesQuery, Response<List<RoleListViewModel>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ICurrentUserService _currentUserService;
    public GetAllBranchRolesQueryHandler(IUnitOfWork unitOfWork, IMapper mapper, ICurrentUserService currentUserService)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _currentUserService = currentUserService;
    }
    public async Task<Response<List<RoleListViewModel>>> Handle(GetAllBranchRolesQuery request, CancellationToken cancellationToken)
    {
        try
        {
            await Task.Delay(0, cancellationToken);
            var branchId = _currentUserService.BranchId ?? throw new UnauthorizedAccessException();
            var branchRepo = _unitOfWork.Repository<Branch>();
            var branchRoleRepo = _unitOfWork.Repository<BranchRole>();

            BranchWithRolesViewModel branch = branchRepo
                .GetAll(x => x.Id == branchId, null, x => x.RolesForUser)
                .ProjectTo<BranchWithRolesViewModel>(_mapper.ConfigurationProvider)
                .Single();
            return Response<List<RoleListViewModel>>.SuccessResponse(branch.RolesForUser.Where(x => x.ToDate == null).ToList());
        }
        catch (Exception ex)
        {
            return Response<List<RoleListViewModel>>.FailureResponse(Errors.Exception(ex));
        }
    }
}
