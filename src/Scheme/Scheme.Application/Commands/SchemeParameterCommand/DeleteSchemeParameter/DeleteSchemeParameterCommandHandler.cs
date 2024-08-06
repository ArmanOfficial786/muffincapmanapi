using Shared.Domain.Constants;
namespace MutualFund.Application.Commands.SchemeParameterCommand.DeleteSchemeParameter;
public class DeleteSchemeParameterCommandHandler : IRequestHandler<DeleteSchemeParameterCommand, Response<string>>
{
    private readonly IUnitOfWork _unitOfWork;
    public DeleteSchemeParameterCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }
    public async Task<Response<string>> Handle(DeleteSchemeParameterCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var repo = _unitOfWork.Repository<SchemeParameter>();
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
