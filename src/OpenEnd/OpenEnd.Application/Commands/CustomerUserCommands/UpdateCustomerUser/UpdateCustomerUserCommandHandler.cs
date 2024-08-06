using OpenEnd.Domain.Entities.CustomerEntites;
using Shared.Application.Interfaces;
using BCrypter = BCrypt.Net.BCrypt;

namespace OpenEnd.Application.Commands.CustomerUserCommands.UpdateCustomerUser;
public class UpdateCustomerUserCommandHandler : IRequestHandler<UpdateCustomerUserCommand, Response<string>>
{
    private readonly IUnitOfWork _unitOfWork;
    public UpdateCustomerUserCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Response<string>> Handle(UpdateCustomerUserCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var customerUserRepo = _unitOfWork.Repository<CustomerUser>();

            CustomerUser? user = await customerUserRepo.GetSingleOrDefaultAsync(x => x.Id == request.Id, false, cancellationToken);
            if (user == null)
            {
                return Response<string>.FailureResponse(Errors.NotFound);
            }
            user.Update(request.UserName, BCrypter.HashPassword(request.Password));
            _ = _unitOfWork.SaveChanges();
            return Response<string>.SuccessResponse(Messages.UpdatedSuccessfully);
        }
        catch (Exception ex)
        {
            return Response<string>.FailureResponse(Errors.Exception(ex));
        }
    }
}
