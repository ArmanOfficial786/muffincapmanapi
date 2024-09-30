namespace OpenEnd.Application.Commands.UnitTransactionCommands;

public class CreateUnitTransactionCommandHandler
    : IRequestHandler<CreateUnitTransactionCommand, Response<UnitTransactionViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ICurrentUserService _currentUserService;
    private readonly PaymentConfig _paymentConfig;
    private readonly ICryptoService _cryptoService;
    private readonly AppConfig _appConfig;
    private readonly IMediator _mediator;

    public CreateUnitTransactionCommandHandler(
        IUnitOfWork unitOfWork,
        IMapper mapper,
        ICurrentUserService currentUserService,
        IOptions<PaymentConfig> paymentConfigOptions,
        ICryptoService cryptoService,
        IOptions<AppConfig> appConfig,
        IMediator mediator
    )
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _currentUserService = currentUserService;
        _paymentConfig = paymentConfigOptions.Value;
        _cryptoService = cryptoService;
        _appConfig = appConfig.Value;
        _mediator = mediator;
    }

    public async Task<Response<UnitTransactionViewModel>> Handle(
        CreateUnitTransactionCommand request,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var schemeRepo = _unitOfWork.Repository<Scheme>();
            var scheme = await schemeRepo.GetByIdAsync(request.SchemeId);
            var customerId =
                _currentUserService.CustomerId ?? throw new UnauthorizedAccessException();
            if (scheme == null)
            {
                return Response<UnitTransactionViewModel>.FailureResponse(Errors.InvalidScheme);
            }

            var schemeCustomerRepo = _unitOfWork.Repository<SchemeCustomer>();

            var customer =
                _unitOfWork
                    .Repository<Customer>()
                    .GetAll(
                        x => x.Id == customerId,
                        null,
                        x => x.Schemes,
                        x => x.Person,
                        x => x.Institution
                    )
                    .FirstOrDefault() ?? throw new UnauthorizedAccessException();

            SchemeCustomer? schemeCustomer = customer.Schemes.FirstOrDefault(x =>
                x.Scheme == scheme
            );

            if (schemeCustomer == null)
            {
                schemeCustomer = customer.AddScheme(scheme);
                schemeCustomer.Submit();
            }
            var source =
                _currentUserService.CustomerId == null
                    ? TransactionSource.Office
                    : TransactionSource.Client;
            var unitTransaction = schemeCustomer.AddTransaction(source);
            var tranDetail = unitTransaction.AddDetail(TransactionType.UP, null, request.Amount);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            StringBuilder remarks = new StringBuilder();
            remarks.AppendFormat(
                "BOID: {0}, Scheme: {1}",
                customer.Person != null ? customer.Person.Boid : customer.Institution!.Boid,
                scheme.SchemeNameEng,
                request.Unit
            );

            if (request.Unit.HasValue)
            {
                remarks.AppendFormat(", Unit: {2}", request.Unit);
            }

            remarks.AppendFormat(", Amount: {0}", request.Amount);

            RequestCreateEvent requestCreateEvent =
                new(ModuleEnum.UnitPurchase, unitTransaction.Id, remarks.ToString());
            await _mediator.Publish(requestCreateEvent, cancellationToken);

            var response = _mapper.Map<UnitTransactionViewModel>(unitTransaction);
            var json = JsonSerializer.Serialize(
                new PaymentDetail()
                {
                    module_id = _paymentConfig.ModuleId,
                    submodule_id = _paymentConfig.SubModuleId,
                    TXNID = unitTransaction.Id.ToString(),
                    TranDescription = "SIP Purchase",
                    Amount = request.Amount,
                    ReturnUrl = _appConfig.WebURL + request.ReturnURL,
                }
            );

            response.Payload = _cryptoService.Encrypt(json, _paymentConfig.Key);
            return Response<UnitTransactionViewModel>.SuccessResponse(
                response,
                Messages.SavedSuccessfully
            );
        }
        catch (Exception ex)
        {
            return Response<UnitTransactionViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
