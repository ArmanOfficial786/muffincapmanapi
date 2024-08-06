using Shared.Domain.Constants;

namespace MutualFund.Application.Commands.SchemeChargeCommand.DeleteSchemeCharge;
public class DeleteSchemeChrageCommandHandler : IRequestHandler<DeleteSchemeChargeCommand, Response<string>>
{
    private readonly IUnitOfWork _unitOfWork;
    public DeleteSchemeChrageCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }
    public async Task<Response<string>> Handle(DeleteSchemeChargeCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var repo = _unitOfWork.Repository<SchemeCharge>();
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
