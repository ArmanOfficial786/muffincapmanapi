using OpenEnd.Application.Commands.CreateSIPCancellation.CreateSIPCancellationCommand;
using OpenEnd.Domain.Entities.CancellationEntities;

namespace OpenEnd.Application.Commands.SIPCustomerCancellation.CreateSIPCancellation;

public class CreateSIPCancellationCommandHandler
    : IRequestHandler<CreateSIPCancellationCommand, Response<SIPCancellationViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ICurrentUserService _currentUserService; 
    private readonly AppConfig _appConfig;
    private readonly IMediator _mediator;

    public CreateSIPCancellationCommandHandler(
        IUnitOfWork unitOfWork,
        IMapper mapper,
        ICurrentUserService currentUserService,       
        IOptions<AppConfig> appConfig,
        IMediator mediator
    )
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _currentUserService = currentUserService;    
        _appConfig = appConfig.Value;
        _mediator = mediator;
    }

    public async Task<Response<SIPCancellationViewModel>> Handle(
        CreateSIPCancellationCommand request,
        CancellationToken cancellationToken
    )
    {
        try
        {

            var customerSIP = _unitOfWork.Repository<CustomerSIP>();
            var customersiprepo = customerSIP.GetById(request.CustomerSIPId);
            if (customersiprepo == null)
            {
                return Response<SIPCancellationViewModel>.FailureResponse(Errors.NotFound);
            }
            var sipCancellationRepo = _unitOfWork.Repository<SIPCancellation>();
            SIPCancellation entity = new(customersiprepo);
            _ = await sipCancellationRepo.InsertAsync(entity);
            customersiprepo.Submit();        
            _ = await _unitOfWork.SaveChangesAsync(cancellationToken);
            var response = _mapper.Map<SIPCancellationViewModel>(entity);
            return Response<SIPCancellationViewModel>.SuccessResponse(response);
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
    }
}
