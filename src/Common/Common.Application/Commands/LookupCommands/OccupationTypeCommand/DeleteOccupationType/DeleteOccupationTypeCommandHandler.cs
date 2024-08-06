namespace Common.Application.Commands.LookupCommands.OccupationTypeCommand.DeleteOccupationType;
public class DeleteOccupationTypeCommandHandler : IRequestHandler<DeleteOccupationTypeCommand, Response<string>>
{

    private readonly IUnitOfWork _unitOfWork;
    public DeleteOccupationTypeCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }
    public async Task<Response<string>> Handle(DeleteOccupationTypeCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var repo = _unitOfWork.Repository<OccupationType>();
            var entityToDelete = await repo.GetByIdAsync(request.id);
            if (entityToDelete == null)
            {
                return Response<string>.FailureResponse(Errors.NotFound);
            }
            repo.Delete(entityToDelete);
            _ = await _unitOfWork.SaveChangesAsync(cancellationToken);
            return Response<string>.SuccessResponse(Messages.DeletedSuccessfully);
        }
        catch (Exception ex)
        {
            return Response<string>.FailureResponse(Errors.Exception(ex));
        }
    }
}
