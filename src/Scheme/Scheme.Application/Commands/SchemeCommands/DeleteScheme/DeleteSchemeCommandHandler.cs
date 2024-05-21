 
using Shared.Domain.Constants;
using Shared.Domain.Entities.LookupEntities;

namespace MutualFund.Application.Commands.SchemeCommands.DeleteScheme;
public class DeleteSchemeCommandHandler : IRequestHandler<DeleteSchemeCommand, Response<string>>
{
    private readonly IUnitOfWork _unitOfWork;
    public DeleteSchemeCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }
    public async Task<Response<string>> Handle(DeleteSchemeCommand request, CancellationToken cancellationToken)
    {
        try
        {
          
            var repo = _unitOfWork.Repository<Scheme>();
            var entityToDelete = await repo.GetByIdAsync(request.Id);
            if (entityToDelete == null)
            {
                return Response<string>.FailureResponse(Errors.NotFound);
            }
            entityToDelete.Terminate();
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return Response<string>.SuccessResponse("Successfully Deleted");


        }
        catch (Exception ex)
        {
            return Response<string>.FailureResponse(Errors.Exception(ex));
        }
    }
}
