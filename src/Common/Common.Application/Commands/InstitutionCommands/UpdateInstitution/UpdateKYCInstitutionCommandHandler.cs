namespace Common.Application.Commands.InstitutionCommands.UpdateInstitution;
public class UpdateKYCInstitutionCommandHandler : IRequestHandler<UpdateKYCInstitutionCommand, Response<InstitutionQueryViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;
    private readonly IMapper _mapper;
    public UpdateKYCInstitutionCommandHandler(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService,
        IMapper mapper
    )
    {
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
        _mapper = mapper;
    }
    public async Task<Response<InstitutionQueryViewModel>> Handle(UpdateKYCInstitutionCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var customerRepo = _unitOfWork.Repository<CustomerUser>();
            var customerId = _currentUserService.CustomerId ?? throw new UnauthorizedAccessException();

            var customerUser = customerRepo.GetAll(x => x.Customer.Id == customerId, null, x => x.Customer.Institution).SingleOrDefault();
            if (customerUser == null || customerUser.Customer.Institution == null)
            {
                return Response<InstitutionQueryViewModel>.FailureResponse(Errors.NotFound);
            }
            customerUser.Customer.Institution.Name = request.Name;
            customerUser.Customer.Institution.TelNo = request.TelNo;
            customerUser.Customer.Institution.Pan = request.Pan;

            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return Response<InstitutionQueryViewModel>.SuccessResponse(
                _mapper.Map<InstitutionQueryViewModel>(customerUser.Customer.Institution),
                Messages.UpdatedSuccessfully
            );
        }
        catch (Exception ex)
        {
            return Response<InstitutionQueryViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
