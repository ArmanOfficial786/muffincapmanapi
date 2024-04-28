using Common.Application.Commands.LookupCommands.DocumentTypeCommand.UpdateDocumentType;

namespace Common.Application.Commands.LookupCommands.InstitutionDesignationCommand.UpdateInstitutionDesignation;
public class UpdateInstitutionDesignationCommandHandler : IRequestHandler<UpdateInstitutionDesignationCommand, Response<InstitutionDesignationViewModel>>
{

    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    // private readonly IValidator<CreateDocumentTypeCommand> _validator;
    public UpdateInstitutionDesignationCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }
    public async Task<Response<InstitutionDesignationViewModel>> Handle(UpdateInstitutionDesignationCommand request, CancellationToken cancellationToken)
    {
        try
        {

            var repo = _unitOfWork.Repository<InstitutionDesignation>();
            InstitutionDesignation? entityToUpdate = await repo.GetByIdAsync(request.Id);
            if (entityToUpdate == null)
            {
                return Response<InstitutionDesignationViewModel>.FailureResponse(Errors.NotFound);
            } 
            entityToUpdate.updateInstitutionDes(request.NameEng, request.NameAlt,request.Description);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            var resp = _mapper.Map<InstitutionDesignationViewModel>(entityToUpdate);
            return Response<InstitutionDesignationViewModel>.SuccessResponse(resp, Messages.UpdatedSuccessfully);
        }
        catch (Exception ex)
        {
            return Response<InstitutionDesignationViewModel>.FailureResponse(Errors.Exception(ex));
        }

    }
}
