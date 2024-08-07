namespace Security.Application.Commands.UserCommands.DeleteUser;
public class DeleteUserCommandHandler : IRequestHandler<DeleteUserCommand, Response<string>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;
    public DeleteUserCommandHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUserService)
    {
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
    }
    public async Task<Response<string>> Handle(DeleteUserCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var userRepo = _unitOfWork.Repository<User>();
            var userStatusRepo = _unitOfWork.Repository<UserStatus>();
            var companyId = _currentUserService.CompanyId ?? throw new UnauthorizedAccessException();

            var user = userRepo
                .GetAll(x => x.Company.Id == companyId && x.Id == request.Id, null, x => x.UserStatuses).First();

            var userStatus = user.UserStatuses.SingleOrDefault(x => x.ToDate == null);

            if (user == null || userStatus == null)
            {
                return Response<string>.FailureResponse(Errors.NotFound);
            }
            user.Terminate(null); // TODO: Add remarks in command
            _ = await _unitOfWork.SaveChangesAsync(cancellationToken);
            return Response<string>.SuccessResponse("Successfully Deleted");
        }
        catch (Exception ex)
        {
            return Response<string>.FailureResponse(Errors.Exception(ex));
        }
        throw new NotImplementedException();
    }
}
