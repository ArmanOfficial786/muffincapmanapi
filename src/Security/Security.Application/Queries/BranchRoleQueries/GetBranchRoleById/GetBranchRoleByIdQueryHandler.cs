using AutoMapper;

namespace Security.Application.Queries.BranchRoleQueries.GetBranchRoleById;
public class GetBranchRoleByIdQueryHandler : IRequestHandler<GetBranchRoleByIdQuery, Response<RoleViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public GetBranchRoleByIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }
    public async Task<Response<RoleViewModel>> Handle(GetBranchRoleByIdQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var branchRolesRepo = _unitOfWork.Repository<BranchRole>();

            RoleViewModel? branchRole = await branchRolesRepo
                .GetSingleOrDefaultAsync<RoleViewModel>(x => x.Id == request.id && x.ToDate == null, true, cancellationToken);

            if (branchRole == null)
            {
                return Response<RoleViewModel>.FailureResponse(Errors.NotFound);
            }

            return Response<RoleViewModel>.SuccessResponse(_mapper.Map<RoleViewModel>(branchRole));
        }
        catch (Exception ex)
        {
            return Response<RoleViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
