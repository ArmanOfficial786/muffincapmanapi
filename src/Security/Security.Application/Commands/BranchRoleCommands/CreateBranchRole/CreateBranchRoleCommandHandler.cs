using AutoMapper;

namespace Security.Application.Commands.BranchRoleCommands.CreateBranchRole;
public class CreateBranchRoleCommandHandler : IRequestHandler<CreateBranchRoleCommand, Response<RoleViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ICurrentUserService _currentUserService;
    public CreateBranchRoleCommandHandler(
        IUnitOfWork unitOfWork,
        IMapper mapper,
        ICurrentUserService currentUserService
    )
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _currentUserService = currentUserService;
    }

    public async Task<Response<RoleViewModel>> Handle(CreateBranchRoleCommand request, CancellationToken cancellationToken)
    {
        try
        {
            Guid? branchId = _currentUserService.BranchId;
            if (branchId != null)
            {
                var branchRepo = _unitOfWork.Repository<Branch>();
                Branch? branch = branchRepo.GetAll(x => x.Id == branchId, null, x => x.RolesForUser).FirstOrDefault();

                if (branch != null)
                {
                    Role role = new(request.Name, request.Desc);
                    if (request.RoleModulePermissions.Count > 0)
                    {
                        var modulePermissionRepo = _unitOfWork.Repository<ModulePermission>();
                        IEnumerable<ModulePermission> modulePermissions = modulePermissionRepo
                            .GetAll(e => request.RoleModulePermissions.Contains(e.Id));
                        foreach (ModulePermission permission in modulePermissions)
                        {
                            role.AddRoleModulePermission(permission);
                        }
                    }
                    BranchRole branchRole = new(role);

                    var branchRoleRepo = _unitOfWork.Repository<BranchRole>();
                    branchRoleRepo.Insert(branchRole);

                    branch.AddBranchRole(branchRole);
                    branchRepo.Update(branch);
                    await _unitOfWork.SaveChangesAsync(cancellationToken);

                    return Response<RoleViewModel>.SuccessResponse(_mapper.Map<RoleViewModel>(branchRole));
                }
            }
            return Response<RoleViewModel>.FailureResponse(Errors.NotFound);
        }
        catch (Exception ex)
        {
            return Response<RoleViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
