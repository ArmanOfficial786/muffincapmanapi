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

            var loggedInUser = _currentUserService.UserInfo ?? throw new UnauthorizedAccessException();
            User? entryBy = userRepo.GetById(loggedInUser.Id) ?? throw new UnauthorizedAccessException();
            int companyId = _currentUserService.CompanyId ?? throw new UnauthorizedAccessException();

            Company company = companyRepo.GetById(companyId)!;

            Branch branch = branchRepo.GetById(request.Branch)!;

            User user = new(company, request.UserName, request.FirstName, request.MiddleName, request.LastName, request.Email, request.Contact, entryBy);
            user.AddToBranch(branch);
            var result = await _userManager.CreateAsync(user);
            if (!result.Succeeded)
            {
                return Response<UserViewModel>.FailureResponse(result.Errors.Select(err => Errors.Custom(err.Code + ": " + err.Description)).ToArray());
            }

            var userVM = _mapper.Map<UserViewModel>(user);
            await _unitOfWork.SaveChangesAsync();
            return Response<UserViewModel>.SuccessResponse(userVM);
        }
        catch (Exception ex)
        {
            return Response<UserViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
