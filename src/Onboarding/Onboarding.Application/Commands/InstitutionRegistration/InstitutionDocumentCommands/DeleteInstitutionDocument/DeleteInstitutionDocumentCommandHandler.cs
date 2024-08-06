namespace Onboarding.Application.Commands.InstitutionRegistration.InstitutionDocumentCommands.DeleteInstitutionDocument;
public class DeleteInstitutionDocumentCommandHandler : IRequestHandler<DeleteInstitutionDocumentCommand, Response<string>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public DeleteInstitutionDocumentCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Response<string>> Handle(DeleteInstitutionDocumentCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var addressRepo = _unitOfWork.Repository<DirtyInstitutionDocument>();

            var documentToDelete = await addressRepo.GetByIdAsync(request.id);
            if (documentToDelete == null)
            {

                return Response<string>.FailureResponse(Errors.NotFound);
            }
            documentToDelete.Terminate();
            _ = await _unitOfWork.SaveChangesAsync();
            return Response<string>.SuccessResponse("Successfully Deleted");

        }
        catch (Exception ex)
        {
            return Response<string>.FailureResponse(Errors.Exception(ex));
        }
    }
}
