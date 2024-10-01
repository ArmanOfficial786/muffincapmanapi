
using AutoMapper;

namespace Security.Application.Commands.CompanyRoleCommands.UpdateCompanyRole;
public class UpdateCompanyRoleCommandHandler : IRequestHandler<UpdateCompanyRoleCommand, Response<RoleViewModel>>
{
    public readonly IUnitOfWork _unitOfWork;
    public readonly IMapper _mapper;
    public UpdateCompanyRoleCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }
    public async Task<Response<RoleViewModel>> Handle(UpdateCompanyRoleCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var companyRoleRepo = _unitOfWork.Repository<CompanyRole>();
            var modulePermissionRepo = _unitOfWork.Repository<ModulePermission>();
            var companyRole = companyRoleRepo
                .GetAll(x => x.Id == request.Id, null, x => x.Role, x => x.Role.RoleModulePermissions)
                .FirstOrDefault();

            if (companyRole == null)
            {
                return Response<RoleViewModel>.FailureResponse(Errors.NotFound);
            }

            var existingPermissionIds = companyRole.Role.RoleModulePermissions.Select(x => x.ModulePermissionId).ToList();
            var permssionIdsToAdd = request.ModulePermissions.Except(existingPermissionIds).ToList();
            var permissionIdsToRemove = existingPermissionIds.Except(request.ModulePermissions).ToList();

            var permissionsToAdd = modulePermissionRepo
                        .GetAll(e => permssionIdsToAdd.Contains(e.Id))
                        .ToList();
            foreach (var permission in permissionsToAdd)
            {
                companyRole.Role.AddRoleModulePermission(permission);
            }
            foreach (var id in permissionIdsToRemove)
            {
                companyRole.Role.RemoveRoleModulePermission(id);
            }

            companyRole.Role.Update(request.Name, request.Desc);
            _ = await _unitOfWork.SaveChangesAsync(cancellationToken);
            return Response<RoleViewModel>.SuccessResponse(_mapper.Map<RoleViewModel>(companyRole), Messages.UpdatedSuccessfully);
        }
        catch (Exception ex)
        {
            return Response<RoleViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
