using OpenEnd.Application.Commands.CreateSIPCancellation.CreateSIPCancellationCommand;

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
            var sipRepo = _unitOfWork.Repository<CustomerSIP>();
            var sip = sipRepo
                .GetAll(s => s.Id == request.CustomerSIPId, null, s => s.Cancellations)
                .SingleOrDefault();
            if (sip == null)
            {
                return Response<SIPCancellationViewModel>.FailureResponse(Errors.NotFound);
            }

            if (sip.Cancellations.Any(c => c.IsUnapproved))
                return Response<SIPCancellationViewModel>.FailureResponse(
                    Errors.SIPCancellationPending
                );

            var cancellation = sip.AddCancellation();
            cancellation.Submit();

            _ = await _unitOfWork.SaveChangesAsync(cancellationToken);

            var evt = new RequestCreateEvent(
                ModuleEnum.SIPCancellation,
                cancellation.Id,
                cancellation.CustomerSIP.SchemeCustomer.Customer.Person?.Boid
                    ?? cancellation.CustomerSIP.SchemeCustomer.Customer.Institution?.Boid
                    ?? cancellation.CustomerSIP.SchemeCustomer.Customer.Person!.FirstName
            );
            await _mediator.Publish(evt, cancellationToken);

            var response = _mapper.Map<SIPCancellationViewModel>(cancellation);
            return Response<SIPCancellationViewModel>.SuccessResponse(response);
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
    }
}
