using AutoMapper;

namespace Security.Application.Commands.UserModulePermissionCommands.AddUserModulePermission;
public class AddUserModulePermissionCommandHandler : IRequestHandler<AddUserModulePermissionCommand, Response<UserViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ICurrentUserService _currentUserService;

    public AddUserModulePermissionCommandHandler(
        IUnitOfWork unitOfWork,
        IMapper mapper,
        ICurrentUserService currentUserService
    )
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _currentUserService = currentUserService;
    }
    public async Task<Response<UserViewModel>> Handle(AddUserModulePermissionCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var userRepo = _unitOfWork.Repository<User>();
            var userModulePermissionRepo = _unitOfWork.Repository<UserModulePermission>();
            var modulePermissionRepo = _unitOfWork.Repository<ModulePermission>();

            User? user = userRepo
                .GetAll(x => x.Id == request.UserId, null, x => x.UserModulePermissions).SingleOrDefault();

            if (user == null)
            {
                return Response<UserViewModel>.FailureResponse(Errors.NotFound);
            }

            List<Guid> permissionIdsToAdd = request.ModulePermissions.Except(user.UserModulePermissions.Select(um => um.ModulePermissionId)).ToList();

            List<ModulePermission> permissionsToAdd = await modulePermissionRepo.GetListAsync(x => permissionIdsToAdd.Contains(x.Id), null, false, cancellationToken);

            permissionsToAdd.ForEach(x => user.AddModulePermission(x));

            userRepo.Update(user);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Response<UserViewModel>.SuccessResponse(_mapper.Map<UserViewModel>(user));
        }
        catch (Exception ex)
        {
            return Response<UserViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
