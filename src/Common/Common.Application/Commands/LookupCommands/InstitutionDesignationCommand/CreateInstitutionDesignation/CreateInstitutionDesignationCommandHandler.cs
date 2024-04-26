using Common.Application.Commands.LookupCommands.DocumentTypeCommand.CreateDocumentType;

namespace Common.Application.Commands.LookupCommands.InstitutionDesignationCommand.CreateInstitutionDesignation;
public class CreateInstitutionDesignationCommandHandler:IRequestHandler<CreateInstitutionDesignationCommand, Response<InstitutionDesignationViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public CreateInstitutionDesignationCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Response<InstitutionDesignationViewModel>> Handle(CreateInstitutionDesignationCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var repo = _unitOfWork.Repository<InstitutionDesignation>();
            InstitutionDesignation entity = new(request.NameEng, request.NameAlt, request.Description);
            await repo.InsertAsync(entity);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            var resp = _mapper.Map<InstitutionDesignationViewModel>(entity);
            return Response<InstitutionDesignationViewModel>.SuccessResponse(resp, Messages.SavedSuccessfully);
        }
        catch (Exception ex)
        {
            return Response<InstitutionDesignationViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
