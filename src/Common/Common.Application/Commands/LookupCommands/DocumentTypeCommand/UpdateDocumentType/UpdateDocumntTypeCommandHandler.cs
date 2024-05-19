using Shared.Application.ViewModel.CommonViewModels;

namespace Common.Application.Commands.LookupCommands.DocumentTypeCommand.UpdateDocumentType;
public class UpdateDocumntTypeCommandHandler : IRequestHandler<UpdateDocumntTypeCommand, Response<LookupViewModel>>
{

    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    // private readonly IValidator<CreateDocumentTypeCommand> _validator;
    public UpdateDocumntTypeCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }
    public async Task<Response<LookupViewModel>> Handle(UpdateDocumntTypeCommand request, CancellationToken cancellationToken)
    {
        try
        {

            var repo = _unitOfWork.Repository<DocumentType>();
            var entityToUpdate = await repo.GetByIdAsync(request.Id);
            if (entityToUpdate == null)
            {
                return Response<LookupViewModel>.FailureResponse(Errors.NotFound);
            }

            entityToUpdate.UpdateDetails(request.NameEng, request.NameAlt);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            var resp = _mapper.Map<LookupViewModel>(entityToUpdate);
            return Response<LookupViewModel>.SuccessResponse(resp, Messages.UpdatedSuccessfully);
        }
        catch (Exception ex)
        {
            return Response<LookupViewModel>.FailureResponse(Errors.Exception(ex));
        }

    }
}
