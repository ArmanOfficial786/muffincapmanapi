using AutoMapper;
using AutoMapper.QueryableExtensions;

namespace Security.Application.Queries.BranchRoleQueries.GetAllBranchRoles;
public class GetAllBranchRolesQueryHandler : IRequestHandler<GetAllBranchRolesQuery, Response<List<RoleShortViewModel>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public GetAllBranchRolesQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }
    public async Task<Response<List<RoleShortViewModel>>> Handle(GetAllBranchRolesQuery request, CancellationToken cancellationToken)
    {
        try
        {
            await Task.Delay(0, cancellationToken);
            var branchRolesRepo = _unitOfWork.Repository<BranchRole>();

            List<RoleShortViewModel> branchRoles = branchRolesRepo
                .GetAll()
                .ProjectTo<RoleShortViewModel>(_mapper.ConfigurationProvider)
                .ToList();
            return Response<List<RoleShortViewModel>>.SuccessResponse(branchRoles);
        }
        catch (Exception ex)
        {
            return Response<List<RoleShortViewModel>>.FailureResponse(Errors.Exception(ex));
        }
    }
}
