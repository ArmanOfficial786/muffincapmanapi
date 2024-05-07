
using AutoMapper;
using Security.Domain.Entities;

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
            CompanyRole? companyRole = companyRoleRepo
                .GetAll(x => x.Id == request.Id, null, x => x.Role, x => x.Role.RoleModulePermissions)
                .FirstOrDefault();

            if (companyRole == null)
            {
                return Response<RoleViewModel>.FailureResponse(Errors.NotFound);
            }

            List<Guid> existingPermissionIds = companyRole.Role.RoleModulePermissions.Select(x => x.ModulePermissionId).ToList();
            List<Guid> permssionIdsToAdd = request.ModulePermissions.Except(existingPermissionIds).ToList();
            List<Guid> permissionIdsToRemove = existingPermissionIds.Except(request.ModulePermissions).ToList();

            List<ModulePermission> permissionsToAdd = modulePermissionRepo
                        .GetAll(e => permssionIdsToAdd.Contains(e.Id))
                        .ToList();
            foreach (ModulePermission permission in permissionsToAdd)
            {
                companyRole.Role.AddRoleModulePermission(permission);
            }
            foreach (Guid id in permissionIdsToRemove)
            {
                companyRole.Role.RemoveRoleModulePermission(id);
            }

            companyRole.Role.Update(request.Name, request.Desc);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return Response<RoleViewModel>.SuccessResponse(_mapper.Map<RoleViewModel>(companyRole));
        }
        catch (Exception ex)
        {
            return Response<RoleViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
