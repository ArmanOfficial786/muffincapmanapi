namespace Onboarding.Application.Commands.PersonRegistration.PersonContactCommands.DeletePersonContact;
public class DeletePersonContactCommandHandler : IRequestHandler<DeletePersonContactCommand, Response<string>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public DeletePersonContactCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Response<string>> Handle(DeletePersonContactCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var addressRepo = _unitOfWork.Repository<DirtyPersonContact>();

            var contactToDelete = await addressRepo.GetByIdAsync(request.id);
            if (contactToDelete == null)
            {

                return Response<string>.FailureResponse(Errors.NotFound);
            }
            contactToDelete.Terminate();
            _ = await _unitOfWork.SaveChangesAsync();
            return Response<string>.SuccessResponse("Successfully Deleted");

        }
        catch (Exception ex)
        {
            return Response<string>.FailureResponse(Errors.Exception(ex));
        }
    }
}
