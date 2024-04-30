using AutoMapper;

namespace Security.Application.Commands.BranchRoleCommands.UpdateBranchRole;
public class UpdateBranchRoleCommandHandler : IRequestHandler<UpdateBranchRoleCommand, Response<RoleViewModel>>
{
    public readonly IUnitOfWork _unitOfWork;
    public readonly IMapper _mapper;
    public UpdateBranchRoleCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }
    public async Task<Response<RoleViewModel>> Handle(UpdateBranchRoleCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var branchRoleRepo = _unitOfWork.Repository<BranchRole>();
            BranchRole? branchRole = branchRoleRepo
                .GetAll(x => x.Id == request.Id, null, x => x.Role, x => x.Role.RoleModulePermissions)
                .FirstOrDefault();

            if (branchRole == null)
            {
                return Response<RoleViewModel>.FailureResponse(Errors.NotFound);
            }

            if (request.RoleModulePermissions.Count > 0)
            {
                List<Guid> permissionsToAdd = request.RoleModulePermissions
                    .Where(x => !branchRole.Role.RoleModulePermissions.Select(x => x.ModulePermissionId).Contains(x))
                    .ToList();

                if (permissionsToAdd.Count > 0)
                {
                    var modulePermissionRepo = _unitOfWork.Repository<ModulePermission>();
                    List<ModulePermission> permissions = modulePermissionRepo
                        .GetAll(e => permissionsToAdd.Contains(e.Id))
                        .ToList();

                    foreach (ModulePermission permission in permissions)
                    {
                        branchRole.Role.AddRoleModulePermission(permission);
                    }
                }
            }

            branchRole.Role.Name = request.Name;
            branchRole.Role.Desc = request.Desc;

            branchRoleRepo.Update(branchRole);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return Response<RoleViewModel>.SuccessResponse(_mapper.Map<RoleViewModel>(branchRole));
        }
        catch (Exception ex)
        {
            return Response<RoleViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
