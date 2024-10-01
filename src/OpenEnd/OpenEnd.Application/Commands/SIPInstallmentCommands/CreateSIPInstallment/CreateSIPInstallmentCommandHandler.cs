using System.Linq;

namespace OpenEnd.Application.Commands.SIPInstallmentCommands.CreateSIPInstallment;

public class CreateSIPInstallmentCommandHandler : IRequestHandler<CreateSIPInstallmentCommand, Response<SIPInstallmentViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ICurrentUserService _currentUserService;
    private readonly PaymentConfig _paymentConfig;
    private readonly ICryptoService _cryptoService;
    private readonly AppConfig _appConfig;
    private readonly IMediator _mediator;

    public CreateSIPInstallmentCommandHandler(
        IUnitOfWork unitOfWork,
        IMapper mapper,
        ICurrentUserService currentUserService,
        IOptions<PaymentConfig> paymentConfigOptions,
        ICryptoService cryptoService,
        IOptions<AppConfig> appConfig,
        IMediator mediator)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _currentUserService = currentUserService;
        _paymentConfig = paymentConfigOptions.Value;
        _cryptoService = cryptoService;
        _appConfig = appConfig.Value;
        _mediator = mediator;
    }
    public async Task<Response<SIPInstallmentViewModel>> Handle(CreateSIPInstallmentCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var sipRepo = _unitOfWork.Repository<CustomerSIP>();
            var installmentRepo = _unitOfWork.Repository<SIPInstallment>();

            var sipinstallments = installmentRepo.GetAll(x => request.SIPInstallmentIds.Contains(x.Id)).ToList();
            if (sipinstallments == null || !sipinstallments.Any() && sipinstallments.Count == request.SIPInstallmentIds.Count)
            {
                return Response<SIPInstallmentViewModel>.FailureResponse(Errors.NotFound);
            }
            var customerId = _currentUserService.CustomerId ?? throw new UnauthorizedAccessException();
            var customer = _unitOfWork.Repository<Customer>()
                .GetAll(x => x.Id == customerId, null, x => x.Schemes)
                .FirstOrDefault() ?? throw new UnauthorizedAccessException();
            var schemeCustomer = customer.Schemes.FirstOrDefault();
            if (schemeCustomer == null)
            {
                return Response<SIPInstallmentViewModel>.FailureResponse(Errors.NotFound);
            }
            var source = _currentUserService.CustomerId == null ? TransactionSource.Office : TransactionSource.Client;
            var unitTransaction = schemeCustomer.AddTransaction(source);
            decimal totalAmount = sipinstallments.Sum(x => x.Amount);
            var tranDetail = unitTransaction.AddDetail(TransactionType.SIP, null, totalAmount);
            foreach (var installment in sipinstallments)
            {
                installment.SetTransactionDetail(tranDetail);
            }
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            var response = _mapper.Map<SIPInstallmentViewModel>(unitTransaction);
            var paymentDetail = new PaymentDetail()
            {
                module_id = _paymentConfig.ModuleId,
                submodule_id = _paymentConfig.SubModuleId,
                TXNID = unitTransaction.Id.ToString(),
                TranDescription = "SIP Purchase",
                Amount = totalAmount,
                ReturnUrl = _appConfig.WebURL + request.ReturnURL,
            };
            response.Payload = _cryptoService.Encrypt(JsonSerializer.Serialize(paymentDetail), _paymentConfig.Key);
            return Response<SIPInstallmentViewModel>.SuccessResponse(response, Messages.SavedSuccessfully);
        }
        catch (Exception ex)
        {
            return Response<SIPInstallmentViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }

}

