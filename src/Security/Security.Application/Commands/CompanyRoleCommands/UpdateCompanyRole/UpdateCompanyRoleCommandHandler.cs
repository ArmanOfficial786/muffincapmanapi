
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
            CompanyRole? companyRole = companyRoleRepo
                .GetAll(x => x.Id == request.Id, null, x => x.Role, x => x.Role.RoleModulePermissions)
                .FirstOrDefault();

            if (companyRole == null)
            {
                return Response<RoleViewModel>.FailureResponse(Errors.NotFound);
            }

            if (request.RoleModulePermissions.Count > 0)
            {
                List<Guid> permissionsToAdd = request.RoleModulePermissions
                    .Where(x => !companyRole.Role.RoleModulePermissions.Select(x => x.ModulePermissionId).Contains(x))
                    .ToList();

                if (permissionsToAdd.Count > 0)
                {
                    var modulePermissionRepo = _unitOfWork.Repository<ModulePermission>();
                    List<ModulePermission> permissions = modulePermissionRepo
                        .GetAll(e => permissionsToAdd.Contains(e.Id))
                        .ToList();

                    foreach (ModulePermission permission in permissions)
                    {
                        companyRole.Role.AddRoleModulePermission(permission);
                    }
                }
            }

            companyRole.Role.Name = request.Name;
            companyRole.Role.Desc = request.Desc;

            companyRoleRepo.Update(companyRole);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return Response<RoleViewModel>.SuccessResponse(_mapper.Map<RoleViewModel>(companyRole));
        }
        catch (Exception ex)
        {
            return Response<RoleViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
