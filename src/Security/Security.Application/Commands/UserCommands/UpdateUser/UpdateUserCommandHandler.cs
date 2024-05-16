using AutoMapper;

namespace Security.Application.Commands.UserCommands.UpdateUser;
public class UpdateUserCommandHandler : IRequestHandler<UpdateUserCommand, Response<UserViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ICurrentUserService _currentUserService;
    public UpdateUserCommandHandler(
        IUnitOfWork unitOfWork,
        IMapper mapper,
        ICurrentUserService currentUserService
    )
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _currentUserService = currentUserService;
    }
    public async Task<Response<UserViewModel>> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var loggedInUser = _currentUserService.UserInfo ?? throw new UnauthorizedAccessException();
            var userRepo = _unitOfWork.Repository<User>();
            var companyRepo = _unitOfWork.Repository<Company>();
            var branchRepo = _unitOfWork.Repository<Branch>();
            var branchUserRepo = _unitOfWork.Repository<BranchUser>();
            var userRoleRepo = _unitOfWork.Repository<UserRole>();
            var branchRoleRepo = _unitOfWork.Repository<BranchRole>();
            var modulePermissionRepo = _unitOfWork.Repository<ModulePermission>();

            
            User entryBy = await userRepo
                .GetSingleOrDefaultAsync(x => x.Id == loggedInUser.Id, false, cancellationToken)
                ?? throw new UnauthorizedAccessException();

            User? user = userRepo
                .GetAll(x => x.Id == request.Id, null, x => x.BranchUsers, x => x.UserRoles, x => x.UserModulePermissions)
                .Single();
            if (user == null)
            {
                return Response<UserViewModel>.FailureResponse(Errors.NotFound);
            }

            var bbbb = branchUserRepo
                .GetAll(x => x.User.Id == request.Id && x.ToDate == null, null, x => x.Branch)
                .Single();
            //if (bbbb.Branch.Id != request.Branch)
            //{
            //    Branch branch = branchRepo.GetById(request.Branch)!;
            //    user.AddToBranch(branch);
            //}

            List<UserRole> existingRoles = userRoleRepo
                .GetAll(x => user.UserRoles.Select(x => x.Id).Contains(x.Id) && x.ToDate == null, null, x => x.Role)
                .ToList();
            List<BranchRole> branchRoles = branchRoleRepo
                .GetAll(x => request.Roles.Contains(x.Id), null, x => x.Role)
                .ToList();

            List<Guid> existingRoleIds = existingRoles.Select(x => x.Role.Id).ToList();
            List<Guid> newRoleIds = branchRoles.Select(x => x.Role.Id).ToList();
            List<Guid> rolesToAdd = newRoleIds.Except(existingRoleIds).ToList();
            List<Guid> rolesToRemove = existingRoleIds.Except(newRoleIds).ToList();

            foreach (Guid id in rolesToRemove)
            {
                user.RemoveRole(id);
            }
            foreach (Guid id in rolesToAdd)
            {
                user.AddRole(branchRoles.Single(x => x.Role.Id == id).Role);
            }

            List<ModulePermission> modulePermissions = await modulePermissionRepo
                .GetListAsync(x => request.ModulePermissions.Contains(x.Id), null, false, cancellationToken);
            List<Guid> existingModulePermissionIds = user.UserModulePermissions.Select(x => x.ModulePermissionId).ToList();
            List<Guid> newModulePermissionIds = modulePermissions.Select(x => x.Id).ToList();
            List<Guid> modulePermissionsToAdd = newModulePermissionIds.Except(existingModulePermissionIds).ToList();
            List<Guid> modulePermissionsToRemove = existingModulePermissionIds.Except(newModulePermissionIds).ToList();

            foreach (Guid id in modulePermissionsToRemove)
            {
                user.RemoveModulePermission(id);
            }
            foreach (Guid id in modulePermissionsToAdd)
            {
                user.AddModulePermission(modulePermissions.Single(x => x.Id == id));
            }

            user.Update(request.UserName, request.FirstName, request.MiddleName, request.LastName, request.Email, request.Contact, entryBy);

            await _unitOfWork.SaveChangesAsync(cancellationToken);
            var userVM = _mapper.Map<UserViewModel>(user);
            foreach (var role in userVM.RoleList)
            {
                role.Id = branchRoles.Single(x => x.Role.Id == role.Id).Id;
            }
            return Response<UserViewModel>.SuccessResponse(userVM);
        }
        catch (Exception ex)
        {
            return Response<UserViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
