using Common.Application.Commands.LookupCommands.OccupationTypeCommand.CreateOccupationType;

namespace Common.Application.Commands.LookupCommands.RelationTypeCommand.CreateRelationType;
public class CreateRelationTypeCommandHandler:IRequestHandler<CreateRelationTypeCommand, Response<LookupViewModel>>
{

    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public CreateRelationTypeCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }
    public async Task<Response<LookupViewModel>> Handle(CreateRelationTypeCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var repo = _unitOfWork.Repository<RelationType>();
            RelationType entity = new(request.NameEng, request.NameAlt);
            await repo.InsertAsync(entity);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            var resp = _mapper.Map<LookupViewModel>(entity);
            return Response<LookupViewModel>.SuccessResponse(resp,Messages.SavedSuccessfully);
        }
        catch (Exception ex)
        {
            return Response<LookupViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
