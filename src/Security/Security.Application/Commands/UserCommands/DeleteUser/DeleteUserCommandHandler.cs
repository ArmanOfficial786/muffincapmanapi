
using Microsoft.AspNetCore.Identity;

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
            User? user = await userRepo.GetSingleOrDefaultAsync(x => x.Id == request.Id, false, cancellationToken);
            if (user == null)
            {
                return Response<string>.FailureResponse(Errors.NotFound);
            }

            //TODO handle user deletion later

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
