using MutualFund.Domain.Entities.NavEntities;
using Shared.Domain.Constants;

namespace MutualFund.Application.Commands.NavCommand.DeleteNav;
public class DeleteNavCommandHandler : IRequestHandler<DeleteNavCommand, Response<string>>
{
    private readonly IUnitOfWork _unitOfWork;
    public DeleteNavCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }
    public async Task<Response<string>> Handle(DeleteNavCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var repo = _unitOfWork.Repository<Nav>();
            var entityToDelete = await repo.GetByIdAsync(request.Id);
            if (entityToDelete == null)
            {
                return Response<string>.FailureResponse(Errors.NotFound);
            }
            entityToDelete.Terminate();
            _ = await _unitOfWork.SaveChangesAsync(cancellationToken);
            return Response<string>.SuccessResponse(Messages.DeletedSuccessfully);

        }
        catch (Exception ex)
        {
            return Response<string>.FailureResponse(Errors.Exception(ex));
        }
    }


}
