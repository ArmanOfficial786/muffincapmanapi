using AutoMapper;
using Microsoft.AspNetCore.Identity;

namespace Security.Application.Commands.UserCommands.UpdateUser;
public class UpdateUserCommandHandler : IRequestHandler<UpdateUserCommand, Response<UserViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ICurrentUserService _currentUserService;
    private readonly UserManager<User> _userManager;
    public UpdateUserCommandHandler(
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
    public async Task<Response<UserViewModel>> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var userRepo = _unitOfWork.Repository<User>();
            var companyRepo = _unitOfWork.Repository<Company>();
            var branchRepo = _unitOfWork.Repository<Branch>();

            var loggedInUser = _currentUserService.UserInfo ?? throw new UnauthorizedAccessException();
            User? entryBy = userRepo.GetById(loggedInUser.Id) ?? throw new UnauthorizedAccessException();

            User? user = userRepo
                .GetAll(x => x.Id == request.Id, null, x => x.BranchUsers)
                .SingleOrDefault();
            if(user == null)
            {
                return Response<UserViewModel>.FailureResponse(Errors.NotFound);
            }
            if (user.BranchUsers.First().Branch.Id != request.Branch)
            {
                Branch branch = branchRepo.GetById(request.Branch)!; 
                user.AddToBranch(branch);
            }

            user.Update(request.UserName, request.FirstName, request.MiddleName, request.LastName, request.Email, request.Contact, entryBy);

            await _unitOfWork.SaveChangesAsync();
            var userVM = _mapper.Map<UserViewModel>(user);
            return Response<UserViewModel>.SuccessResponse(userVM);
        }
        catch (Exception ex)
        {
            return Response<UserViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
