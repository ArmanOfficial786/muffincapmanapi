namespace Common.Application.Commands.LookupCommands.RelationTypeCommand.CreateRelationType;
public class CreateRelationTypeCommandHandler : IRequestHandler<CreateRelationTypeCommand, Response<LookupViewModel>>
{

    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ICurrentUserService _currentUserService;
    public CreateRelationTypeCommandHandler(IUnitOfWork unitOfWork, IMapper mapper, ICurrentUserService currentUserService)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _currentUserService = currentUserService;
    }
    public async Task<Response<LookupViewModel>> Handle(CreateRelationTypeCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var repo = _unitOfWork.Repository<RelationType>();
            var companyId = _currentUserService.CompanyId ?? throw new UnauthorizedAccessException();
            var companyRepo = _unitOfWork.Repository<Company>();
            var company = (await companyRepo.GetSingleOrDefaultAsync(x => x.Id == companyId, false, cancellationToken))!;
            RelationType entity = new(company, request.NameEng, request.NameAlt);
            _ = await repo.InsertAsync(entity);
            _ = await _unitOfWork.SaveChangesAsync(cancellationToken);
            var resp = _mapper.Map<LookupViewModel>(entity);
            return Response<LookupViewModel>.SuccessResponse(resp, Messages.SavedSuccessfully);
        }
        catch (Exception ex)
        {
            return Response<LookupViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
