using Shared.Application.ViewModel.CommonViewModels;

namespace Common.Application.Commands.LookupCommands.DocumentTypeCommand.CreateDocumentType;
public class CreateDocumentTypeCommandHandler : IRequestHandler<CreateDocumentTypeCommand, Response<LookupViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public CreateDocumentTypeCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Response<LookupViewModel>> Handle(CreateDocumentTypeCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var repo = _unitOfWork.Repository<DocumentType>();
            DocumentType entity = new(request.NameEng, request.NameAlt);
            await repo.InsertAsync(entity);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            var resp = _mapper.Map<LookupViewModel>(entity);
            return Response<LookupViewModel>.SuccessResponse(resp, Messages.SavedSuccessfully);
        }
        catch (Exception ex)
        {
            return Response<LookupViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
