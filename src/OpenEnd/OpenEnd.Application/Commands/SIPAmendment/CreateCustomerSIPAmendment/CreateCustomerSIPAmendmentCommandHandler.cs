namespace OpenEnd.Application.Commands.SIPAmendment.CreateCustomerSIPAmendment;

public class CreateCustomerSIPAmendmentCommandHandler
    : IRequestHandler<CreateCustomerSIPAmendmentCommand, Response<CustomerSIPAmendmentViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ICurrentUserService _currentUserService;
    private readonly ICryptoService _cryptoService;
    private readonly PaymentConfig _paymentConfig;
    private readonly AppConfig _appConfig;
    private readonly IMediator _mediator;

    public CreateCustomerSIPAmendmentCommandHandler(
        IUnitOfWork unitOfWork,
        IMapper mapper,
        ICurrentUserService currentUserService,
        ICryptoService cryptoService,
        IOptions<PaymentConfig> paymentConfigOptions,
        IOptions<AppConfig> appConfig,
        IMediator mediator
    )
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _currentUserService = currentUserService;
        _cryptoService = cryptoService;
        _paymentConfig = paymentConfigOptions.Value;
        _appConfig = appConfig.Value;
        _mediator = mediator;
    }

    public async Task<Response<CustomerSIPAmendmentViewModel>> Handle(
        CreateCustomerSIPAmendmentCommand request,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var sipRepo = _unitOfWork.Repository<CustomerSIP>();
            var sip = sipRepo
                .GetAll(
                    s => s.Id == request.SipId,
                    null,
                    s => s.Amendments,
                    s => s.SchemeCustomer,
                    s => s.SchemeCustomer.Customer,
                    s => s.SchemeCustomer.Customer.Person,
                    s => s.SchemeCustomer.Customer.Institution
                )
                .SingleOrDefault();

            if (sip == null)
            {
                return Response<CustomerSIPAmendmentViewModel>.FailureResponse(Errors.NotFound);
            }

            CustomerSIPAmendment amendment = sip.Amend(
                request.StartDate,
                request.EndDate,
                request.IntervalType,
                request.Amount,
                sip.PaymentType
            );
            amendment.Submit();
            _ = await _unitOfWork.SaveChangesAsync(cancellationToken);

            RequestCreateEvent evt =
                new(
                    ModuleEnum.SIPRegistration,
                    sip.Id,
                    sip.SchemeCustomer.Customer.Person?.Boid
                        ?? sip.SchemeCustomer.Customer.Institution!.Boid // If customer is not a person, it is surely an institution
                );
            await _mediator.Publish(evt, cancellationToken);
            amendment.AddDomainEvent(evt);

            var resp = _mapper.Map<CustomerSIPAmendmentViewModel>(amendment);
            return Response<CustomerSIPAmendmentViewModel>.SuccessResponse(
                resp,
                Messages.SavedSuccessfully
            );
        }
        catch (Exception ex)
        {
            return Response<CustomerSIPAmendmentViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
