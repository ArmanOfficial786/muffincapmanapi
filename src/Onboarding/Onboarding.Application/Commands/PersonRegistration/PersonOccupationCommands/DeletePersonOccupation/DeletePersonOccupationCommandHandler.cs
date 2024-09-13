namespace Onboarding.Application.Commands.PersonRegistration.PersonOccupationCommands.DeletePersonOccupation;
public class DeletePersonOccupationCommandHandler : IRequestHandler<DeletePersonOccupationCommand, Response<string>>
{
    private readonly IUnitOfWork _unitOfWork;
    public DeletePersonOccupationCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Response<string>> Handle(DeletePersonOccupationCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var addressRepo = _unitOfWork.Repository<DirtyPersonOccupation>();

            var occupationToDelete = await addressRepo.GetByIdAsync(request.id);
            if (occupationToDelete == null)
            {

                return Response<string>.FailureResponse(Errors.NotFound);
            }
            occupationToDelete.Terminate();
            _ = await _unitOfWork.SaveChangesAsync();
            return Response<string>.SuccessResponse("Successfully Deleted");

        }
        catch (Exception ex)
        {
            return Response<string>.FailureResponse(Errors.Exception(ex));
        }
    }
}

