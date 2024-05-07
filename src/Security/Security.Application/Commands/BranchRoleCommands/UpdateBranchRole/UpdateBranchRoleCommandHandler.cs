using AutoMapper;
using Security.Domain.Entities;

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
            var modulePermissionRepo = _unitOfWork.Repository<ModulePermission>();
            BranchRole? branchRole = branchRoleRepo
                .GetAll(x => x.Id == request.Id, null, x => x.Role, x => x.Role.RoleModulePermissions)
                .FirstOrDefault();

            if (branchRole == null)
            {
                return Response<RoleViewModel>.FailureResponse(Errors.NotFound);
            }

            List<Guid> existingPermissionIds = branchRole.Role.RoleModulePermissions.Select(x => x.ModulePermissionId).ToList();
            List<Guid> permssionIdsToAdd = request.ModulePermissions.Except(existingPermissionIds).ToList();
            List<Guid> permissionIdsToRemove = existingPermissionIds.Except(request.ModulePermissions).ToList();

            List<ModulePermission> permissionsToAdd = modulePermissionRepo
                        .GetAll(e => permssionIdsToAdd.Contains(e.Id))
                        .ToList();
            foreach (ModulePermission permission in permissionsToAdd)
            {
                branchRole.Role.AddRoleModulePermission(permission);
            }
            foreach (Guid id in permissionIdsToRemove)
            {
                branchRole.Role.RemoveRoleModulePermission(id);
            }

            branchRole.Role.Update(request.Name, request.Desc);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return Response<RoleViewModel>.SuccessResponse(_mapper.Map<RoleViewModel>(branchRole));
        }
        catch (Exception ex)
        {
            return Response<RoleViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
