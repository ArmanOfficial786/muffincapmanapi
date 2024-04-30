using AutoMapper;
using AutoMapper.QueryableExtensions;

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
            await Task.Delay(0, cancellationToken);
            var branchRolesRepo = _unitOfWork.Repository<BranchRole>();

            RoleViewModel? branchRole = branchRolesRepo
                .GetAll(x => x.Id == request.id && x.ToDate == null, null, x => x.Role)
                .ProjectTo<RoleViewModel>(_mapper.ConfigurationProvider)
                .FirstOrDefault();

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
