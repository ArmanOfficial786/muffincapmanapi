namespace Security.Application.Commands.UserCommands.DeleteUser;
public class DeleteUserCommandHandler : IRequestHandler<DeleteUserCommand, Response<string>>
{
    private readonly IUnitOfWork _unitOfWork;
    public DeleteUserCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }
    public async Task<Response<string>> Handle(DeleteUserCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var userRepo = _unitOfWork.Repository<User>();
            var userStatusRepo = _unitOfWork.Repository<UserStatus>();
            User? user = await userRepo.GetSingleOrDefaultAsync(x => x.Id == request.Id, false, cancellationToken);
            UserStatus? userStatus = await userStatusRepo
                .GetSingleOrDefaultAsync(x => x.User.Id == request.Id, false, cancellationToken);
            if (user == null || userStatus == null)
            {
                return Response<string>.FailureResponse(Errors.NotFound);
            }
            userStatus.Terminate();
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return Response<string>.SuccessResponse("Successfully Deleted");
        }
        catch (Exception ex)
        {
            return Response<string>.FailureResponse(Errors.Exception(ex));
        }
        throw new NotImplementedException();
    }
}
