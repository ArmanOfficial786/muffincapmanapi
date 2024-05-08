using Onboarding.Application.Commands.PersonRegistration.PersonContactCommands.DeletePersonContact;

namespace Onboarding.Application.Commands.PersonRegistration.PersonDocumentCommands.DeletePersonDocument;
internal class DeletePersonDocumentCommandHandler : IRequestHandler<DeletePersonDocumentCommand, Response<string>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public DeletePersonDocumentCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Response<string>> Handle(DeletePersonDocumentCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var addressRepo = _unitOfWork.Repository<DirtyPersonDocument>();

            var documentToDelete = await addressRepo.GetByIdAsync(request.id);
            if (documentToDelete == null)
            {

                return Response<string>.FailureResponse(Errors.NotFound);
            }
            documentToDelete.Terminate();
            await _unitOfWork.SaveChangesAsync();
            return Response<string>.SuccessResponse("Successfully Deleted");

        }
        catch (Exception ex)
        {
            return Response<string>.FailureResponse(Errors.Exception(ex));
        }
    }
}
