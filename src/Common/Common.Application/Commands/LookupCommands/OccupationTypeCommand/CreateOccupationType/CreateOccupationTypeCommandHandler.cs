namespace Common.Application.Commands.LookupCommands.OccupationTypeCommand.CreateOccupationType;
public class CreateOccupationTypeCommandHandler : IRequestHandler<CreateOccupationTypeCommand, Response<LookupViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ICurrentUserService _currentUserService;
    public CreateOccupationTypeCommandHandler(IUnitOfWork unitOfWork, IMapper mapper, ICurrentUserService currentUserService)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _currentUserService = currentUserService;
    }
    public async Task<Response<LookupViewModel>> Handle(CreateOccupationTypeCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var repo = _unitOfWork.Repository<OccupationType>();
            var companyId = _currentUserService.CompanyId ?? throw new UnauthorizedAccessException();
            var companyRepo = _unitOfWork.Repository<Company>();
            var company = (await companyRepo.GetSingleOrDefaultAsync(x => x.Id == companyId, false, cancellationToken))!;
            OccupationType entity = new(company, request.NameEng, request.NameAlt);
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
