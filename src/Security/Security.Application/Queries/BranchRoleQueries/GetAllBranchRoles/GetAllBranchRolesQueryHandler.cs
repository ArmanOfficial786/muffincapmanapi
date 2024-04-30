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

            Branch branch = branchRepo
                .GetAll(x => x.Id == branchId, null, x => x.RolesForUser)
                .Single();

            var roles = branch.RolesForUser.ToList();

            for (int i = 0; i < roles.Count; i++)
            {
                roles[i] = branchRoleRepo.GetAll(x => x.Id == roles[i].Id && x.ToDate == null, null, x => x.Role).Single();
            }
            return Response<List<RoleListViewModel>>.SuccessResponse(_mapper.Map<List<RoleListViewModel>>(roles));
        }
        catch (Exception ex)
        {
            return Response<List<RoleListViewModel>>.FailureResponse(Errors.Exception(ex));
        }
    }
}
