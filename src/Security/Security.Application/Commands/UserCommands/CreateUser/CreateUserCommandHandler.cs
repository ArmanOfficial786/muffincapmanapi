using AutoMapper;
using Microsoft.AspNetCore.Identity;

namespace Security.Application.Commands.UserCommands.CreateUser;
public class CreateDocumentTypeCommandHandler : IRequestHandler<CreateUserCommand, Response<UserViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ICurrentUserService _currentUserService;
    private readonly UserManager<User> _userManager;
    public CreateDocumentTypeCommandHandler(
        IUnitOfWork unitOfWork,
        IMapper mapper,
        ICurrentUserService currentUserService,
        UserManager<User> userManager
    )
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _currentUserService = currentUserService;
        _userManager = userManager;
    }

    public async Task<Response<UserViewModel>> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var userRepo = _unitOfWork.Repository<User>();
            var companyRepo = _unitOfWork.Repository<Company>();
            var branchRepo = _unitOfWork.Repository<Branch>();
            var branchRoleRepo = _unitOfWork.Repository<BranchRole>();
            var userStatusRepo = _unitOfWork.Repository<UserStatus>();

            var loggedInUserId = _currentUserService.UserInfo?.Id ?? throw new UnauthorizedAccessException();
            User entryBy = await userRepo.GetSingleOrDefaultAsync(x => x.Id == loggedInUserId, false, cancellationToken)
                                ?? throw new UnauthorizedAccessException();
            int companyId = _currentUserService.CompanyId ?? throw new UnauthorizedAccessException();

            Company company = (await companyRepo.GetSingleOrDefaultAsync(x => x.Id == companyId, false, cancellationToken))!;

            Branch? branch = (await branchRepo.GetSingleOrDefaultAsync(x => x.Id == request.Branch, false, cancellationToken));
            if (branch == null)
            {
                return Response<UserViewModel>.FailureResponse(Errors.BranchIsRequired);
            }

            User user = new(company, request.UserName, request.FirstName, request.MiddleName, request.LastName, request.Email, request.Contact, entryBy);
            user.AddToBranch(branch);
            if (request.Roles == null || request.Roles.Count < 1)
            {
                return Response<UserViewModel>.FailureResponse(Errors.RoleIsRequired);
            }
            List<BranchRole> branchRoles = branchRoleRepo.GetAll(x => request.Roles.Contains(x.Id), null, x => x.Role).ToList();
            if (branchRoles == null || branchRoles.Count < 1)
            {
                return Response<UserViewModel>.FailureResponse(Errors.RoleIsRequired);
            }
            foreach (BranchRole branchRole in branchRoles)
            {
                user.AddRole(branchRole.Role);
            }

            var result = await _userManager.CreateAsync(user);
            if (!result.Succeeded)
            {
                return Response<UserViewModel>.FailureResponse(result.Errors.Select(err => Errors.Custom(err.Code + ": " + err.Description)).ToArray());
            }

            UserStatus userStatus = new(user, "user created");
            userStatusRepo.Insert(userStatus);

            await _unitOfWork.SaveChangesAsync();

            UserViewModel userVM = _mapper.Map<UserViewModel>(user);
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
