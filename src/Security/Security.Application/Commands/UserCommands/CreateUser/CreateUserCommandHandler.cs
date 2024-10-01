using System.Web;
using AutoMapper;
using Microsoft.AspNetCore.Identity;

namespace Security.Application.Commands.UserCommands.CreateUser;

public class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, Response<UserViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ICurrentUserService _currentUserService;
    private readonly UserManager<User> _userManager;
    private readonly IMediator _mediator;
    private readonly MailConfig _mailConfig;

    public CreateUserCommandHandler(
        IUnitOfWork unitOfWork,
        IMapper mapper,
        ICurrentUserService currentUserService,
        UserManager<User> userManager,
        IMediator mediator,
        IOptions<MailConfig> options
    )
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _currentUserService = currentUserService;
        _userManager = userManager;
        _mediator = mediator;
        _mailConfig = options.Value;
    }

    public async Task<Response<UserViewModel>> Handle(
        CreateUserCommand request,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var loggedInUserId =
                _currentUserService.UserInfo?.Id ?? throw new UnauthorizedAccessException();
            var companyId =
                _currentUserService.CompanyId ?? throw new UnauthorizedAccessException();
            var agentId = _currentUserService.AgentId ?? throw new UnauthorizedAccessException();
            if (request.Roles == null || request.Roles.Count < 1)
            {
                return Response<UserViewModel>.FailureResponse(Errors.RoleIsRequired);
            }
            var userRepo = _unitOfWork.Repository<User>();
            var companyRepo = _unitOfWork.Repository<Company>();
            var agentRepo = _unitOfWork.Repository<Agent>();
            var agentRoleRepo = _unitOfWork.Repository<AgentRole>();
            var userStatusRepo = _unitOfWork.Repository<UserStatus>();
            var modulePermissionRepo = _unitOfWork.Repository<ModulePermission>();

            var entryBy =
                await userRepo.GetSingleOrDefaultAsync(
                    x => x.Id == loggedInUserId,
                    false,
                    cancellationToken
                ) ?? throw new UnauthorizedAccessException();

            var company = (
                await companyRepo.GetSingleOrDefaultAsync(
                    x => x.Id == companyId,
                    false,
                    cancellationToken
                )
            )!;
            var agent = await agentRepo.GetSingleOrDefaultAsync(
                x => x.Id == agentId,
                false,
                cancellationToken
            );
            if (agent == null)
            {
                return Response<UserViewModel>.FailureResponse(Errors.AgentNotFoundForBranch);
            }

            User user =
                new(
                    company,
                    request.UserName,
                    request.FirstName,
                    request.MiddleName,
                    request.LastName,
                    request.Email,
                    request.Contact,
                    entryBy
                );
            user.AddToAgent(agent);

            var agentRoles = agentRoleRepo
                .GetAll(x => request.Roles.Contains(x.Id), null, x => x.Role)
                .ToList();
            if (agentRoles == null || agentRoles.Count < 1)
            {
                return Response<UserViewModel>.FailureResponse(Errors.RoleIsRequired);
            }

            agentRoles.ForEach(x => user.AddRole(x.Role));

            var permissionsToAdd = await modulePermissionRepo.GetListAsync(
                x => request.ModulePermissions.Contains(x.Id),
                null,
                false,
                cancellationToken
            );
            permissionsToAdd.ForEach(x => user.AddModulePermission(x));

            var result = await _userManager.CreateAsync(user);
            if (!result.Succeeded)
            {
                return Response<UserViewModel>.FailureResponse(
                    result
                        .Errors.Select(err => Errors.Custom(err.Code + ": " + err.Description))
                        .ToArray()
                );
            }
            string token = await _userManager.GeneratePasswordResetTokenAsync(user);
            string encodedToken = HttpUtility.UrlEncode(token);
            string encodedEmail = HttpUtility.UrlEncode(request.Email);
            var evt = new UserCreatedEvent(
                user.FullName!,
                user.UserName,
                user.Email!,
                _mailConfig.OfficeURL
                    + string.Format(_mailConfig.OfficeNewUserUrl, encodedToken, encodedEmail)
            );
            await _mediator.Publish(evt);

            _ = await _unitOfWork.SaveChangesAsync();

            var userVM = _mapper.Map<UserViewModel>(user);
            foreach (var role in userVM.RoleList)
            {
                role.Id = agentRoles.Single(x => x.Role.Id == role.Id).Id;
            }
            return Response<UserViewModel>.SuccessResponse(userVM);
        }
        catch (Exception ex)
        {
            return Response<UserViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
