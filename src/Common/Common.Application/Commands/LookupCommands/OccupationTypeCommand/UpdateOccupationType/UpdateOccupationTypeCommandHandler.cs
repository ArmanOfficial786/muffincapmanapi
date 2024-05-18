using Shared.Application.ViewModel.CommonViewModels;

namespace Common.Application.Commands.LookupCommands.OccupationTypeCommand.UpdateOccupationType;
public class UpdateOccupationTypeCommandHandler : IRequestHandler<UpdateOccupationTypeCommand, Response<LookupViewModel>>
{

    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    // private readonly IValidator<CreateDocumentTypeCommand> _validator;
    public UpdateOccupationTypeCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }
    public async Task<Response<LookupViewModel>> Handle(UpdateOccupationTypeCommand request, CancellationToken cancellationToken)
    {
        try
        {

            var repo = _unitOfWork.Repository<OccupationType>();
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
