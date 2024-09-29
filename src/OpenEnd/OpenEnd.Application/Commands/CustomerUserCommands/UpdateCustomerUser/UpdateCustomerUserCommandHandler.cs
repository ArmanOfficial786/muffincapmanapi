namespace OpenEnd.Application.Commands.CustomerUserCommands.UpdateCustomerUser;

public class UpdateCustomerUserCommandHandler
    : IRequestHandler<UpdateCustomerUserCommand, Response<string>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IHashService _hashService;

    public UpdateCustomerUserCommandHandler(IUnitOfWork unitOfWork, IHashService hashService)
    {
        _unitOfWork = unitOfWork;
        _hashService = hashService;
    }

    public async Task<Response<string>> Handle(
        UpdateCustomerUserCommand request,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var customerUserRepo = _unitOfWork.Repository<CustomerUser>();

            CustomerUser? user = await customerUserRepo.GetSingleOrDefaultAsync(
                x => x.Id == request.Id,
                false,
                cancellationToken
            );
            if (user == null)
            {
                return Response<string>.FailureResponse(Errors.NotFound);
            }
            user.Update(request.UserName, _hashService.GetBcryptHash(request.Password));
            _ = _unitOfWork.SaveChanges();
            return Response<string>.SuccessResponse(Messages.UpdatedSuccessfully);
        }
        catch (Exception ex)
        {
            return Response<string>.FailureResponse(Errors.Exception(ex));
        }
    }
}
