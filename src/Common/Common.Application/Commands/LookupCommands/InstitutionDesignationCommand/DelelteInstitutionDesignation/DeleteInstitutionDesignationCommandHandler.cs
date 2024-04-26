using Common.Application.Commands.LookupCommands.DocumentTypeCommand.DeleteDocumentType;

namespace Common.Application.Commands.LookupCommands.InstitutionDesignationCommand.DelelteInstitutionDesignation;
public class DeleteInstitutionDesignationCommandHandler : IRequestHandler<DeleteInstitutionDesignationCommand, Response<String>>
{
    private readonly IUnitOfWork _unitOfWork;
    public DeleteInstitutionDesignationCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }
    public async Task<Response<string>> Handle(DeleteInstitutionDesignationCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var repo = _unitOfWork.Repository<InstitutionDesignation>();
            var entityToDelete = await repo.GetByIdAsync(request.id);
            if (entityToDelete == null)
            {
                return Response<string>.FailureResponse(Errors.NotFound);
            }
            repo.Delete(entityToDelete);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return Response<string>.SuccessResponse(Messages.DeletedSuccessfully);
        }
        catch (Exception ex)
        {
            return Response<string>.FailureResponse(Errors.Exception(ex));
        }
    }
}
