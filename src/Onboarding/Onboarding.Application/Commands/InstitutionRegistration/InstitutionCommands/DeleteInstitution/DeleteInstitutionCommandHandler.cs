namespace Onboarding.Application.Commands.InstitutionRegistration.InstitutionCommands.DeleteInstitution;
public class DeleteInstitutionCommandHandler : IRequestHandler<DeleteInstitutionCommand, Response<string>>
{

    private readonly IUnitOfWork _unitOfWork;
    public DeleteInstitutionCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Response<string>> Handle(DeleteInstitutionCommand request, CancellationToken cancellation)
    {
        try
        {
            var InstitutionRepo = _unitOfWork.Repository<DirtyInstitution>();
            var InstitutionToDelete = await InstitutionRepo.GetByIdAsync(request.institutionId);
            if (InstitutionToDelete == null)
            {
                return Response<string>.FailureResponse(Errors.NotFound);
            }
            InstitutionRepo.Delete(InstitutionToDelete);
            _ = await _unitOfWork.SaveChangesAsync(cancellation);
            return Response<string>.SuccessResponse(Messages.DeletedSuccessfully);
        }
        catch (Exception ex)
        {
            return Response<string>.FailureResponse(Errors.Exception(ex));
        }
    }
}
