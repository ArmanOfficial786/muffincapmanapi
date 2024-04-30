using AutoMapper;

namespace Security.Application.Commands.CompanyRoleCommands.CreateCompanyRole;
public class CreateCompanyRoleCommandHandler : IRequestHandler<CreateCompanyRoleCommand, Response<RoleViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ICurrentUserService _currentUserService;
    public CreateCompanyRoleCommandHandler(
        IUnitOfWork unitOfWork,
        IMapper mapper,
        ICurrentUserService currentUserService
    )
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _currentUserService = currentUserService;
    }

    public async Task<Response<RoleViewModel>> Handle(CreateCompanyRoleCommand request, CancellationToken cancellationToken)
    {
        try
        {
            int? companyId = _currentUserService.CompanyId;

            if (companyId == null)
                throw new UnauthorizedAccessException();

            var companyRepo = _unitOfWork.Repository<Company>();
            Company? company = companyRepo
                .GetAll(x => x.Id == companyId, null, x => x.RolesForAgent)
                .FirstOrDefault();

            if (company == null)
                throw new UnauthorizedAccessException();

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
            CompanyRole companyRole = new(role);

            company.AddCompanyRole(companyRole);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Response<RoleViewModel>.SuccessResponse(_mapper.Map<RoleViewModel>(companyRole));
        }
        catch (Exception ex)
        {
            return Response<RoleViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
