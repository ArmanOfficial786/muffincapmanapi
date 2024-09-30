//using System.Transactions;
//using MutualFund.Domain.Entities.NavEntities;
//using MutualFund.Domain.Entities.SchemeEntities;
//using OpenEnd.Domain.Enums.SIP;

//namespace OpenEnd.Application.Commands.SIPInstallmentCommands.CreateSIPInstallment;
//public class CreateSIPInstallmentCommandHandler : IRequestHandler<CreateSIPInstallmentCommand, Response<SIPInstallmentViewModel>>
//{
//    private readonly IUnitOfWork _unitOfWork;
//    private readonly IMapper _mapper;
//    private readonly ICurrentUserService _currentUserService;
//    private readonly PaymentConfig _paymentConfig;
//    private readonly ICryptoService _cryptoService;
//    private readonly AppConfig _appConfig;
//    private readonly IMediator _mediator;

//    public CreateSIPInstallmentCommandHandler(IUnitOfWork unitOfWork, IMapper mapper, ICurrentUserService currentUserService, IOptions<PaymentConfig> paymentConfigOptions,
//        ICryptoService cryptoService,
//        IOptions<AppConfig> appConfig,
//        IMediator mediator)
//    {
//        _unitOfWork = unitOfWork;
//        _mapper = mapper;
//        _currentUserService = currentUserService;
//        _paymentConfig = paymentConfigOptions.Value;
//        _cryptoService = cryptoService;
//        _appConfig = appConfig.Value;
//        _mediator = mediator;
//    }
//    public async Task<Response<SIPInstallmentViewModel>> Handle(CreateSIPInstallmentCommand request, CancellationToken cancellationToken)
//    {
//        try
//        {            
//            var sIPInstallmentrepo = _unitOfWork.Repository<SIPInstallment>();
//            var scheme = await sIPInstallmentrepo.GetByIdAsync(request.SIPId);
//            if (scheme == null)
//            {
//                return Response<SIPInstallmentViewModel>.FailureResponse(Errors.NotFound);
//            }
//            //var customerId = _currentUserService.CustomerId ?? throw new UnauthorizedAccessException();
//            var schemeCustomerUnit = sIPInstallmentrepo
//            .GetAll(x => x.Id == x.Id);
//            var schemeCustomerRepo = _unitOfWork.Repository<SchemeCustomer>();
//            //var customer = _unitOfWork.Repository<Customer>()
//            //    .GetAll(x => x.Id == customerId, null, x => x.Schemes, x => x.Person, x => x.Institution).FirstOrDefault()
//            //?? throw new UnauthorizedAccessException();

//            //SchemeCustomer? schemeCustomer = customer.Schemes.FirstOrDefault(x => x.Scheme =scheme);
//            //var source = _currentUserService.CustomerId == null ? TransactionSource.Office : TransactionSource.Client;
//            //var unitTransaction = schemeCustomer.AddTransaction(source);
//            //var tranDetail = unitTransaction.AddDetail(TransactionType.SIP, null, request.Amount);
//            //await _unitOfWork.SaveChangesAsync(cancellationToken);

//            //var response = _mapper.Map<SIPInstallmentViewModel>(unitTransaction);
//            //var json = JsonSerializer.Serialize(new PaymentDetail()
//            //{
//            //    module_id = _paymentConfig.ModuleId,
//            //    submodule_id = _paymentConfig.SubModuleId,
//            //    TXNID = unitTransaction.Id.ToString(),
//            //    TranDescription = "SIP Purchase",
//            //    Amount = request.Amount,
//            //    ReturnUrl = _appConfig.WebURL + request.ReturnURL,
//            //});
//           // response.Payload = _cryptoService.Encrypt(json, _paymentConfig.Key);
//            return Response<SIPInstallmentViewModel>.SuccessResponse(Messages.SavedSuccessfully);
//        }
//        catch (Exception ex)
//        {
//            return Response<SIPInstallmentViewModel>.FailureResponse(Errors.Exception(ex));
//        }
//    }
//}

using System.Net.WebSockets;
using System.Transactions;
using MutualFund.Domain.Entities.NavEntities;
using MutualFund.Domain.Entities.SchemeEntities;
using OpenEnd.Domain.Enums.SIP;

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
            var sip = sipRepo.GetAll(x => x.Id == request.SIPId, null, x => x.Installments).SingleOrDefault();
            if (sip == null)
            {
                return Response<SIPInstallmentViewModel>.FailureResponse(Errors.NotFound);
            }
            var installmentId = sip.Installments.First(i => i.installmentStatus == InstallmentStatus.Unpaid).Id;
            var installment = installmentRepo.GetAll(x => x.Id == installmentId, null, x => x.TransactionDetail).Single();


            //var schemeCustomerRepo = _unitOfWork.Repository<SchemeCustomer>();           
            var customerId = Guid.Parse("A1F25188-8BE9-4770-B99B-9FE088118E22");
                  //_currentUserService.CustomerId 
                  //?? request.CustomerId
                  //?? throw new UnauthorizedAccessException();
            var customer = _unitOfWork.Repository<Customer>()
               .GetAll(x => x.Id == customerId, null, x => x.Schemes).FirstOrDefault()
               ?? throw new UnauthorizedAccessException();
            SchemeCustomer? schemeCustomer = customer.Schemes.FirstOrDefault();
            if (schemeCustomer == null)
            {
                return Response<SIPInstallmentViewModel>.FailureResponse(Errors.NotFound);
            }
            var source = _currentUserService.CustomerId == null ? TransactionSource.Office : TransactionSource.Client;
            var unitTransaction = schemeCustomer.AddTransaction(source);
            var tranDetail = unitTransaction.AddDetail(TransactionType.SIP, null, request.Amount);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            var response = _mapper.Map<SIPInstallmentViewModel>(unitTransaction);
            var paymentDetail = new PaymentDetail()
            {
                module_id = _paymentConfig.ModuleId,
                submodule_id = _paymentConfig.SubModuleId,
                TXNID = unitTransaction.Id.ToString(),
                TranDescription = "SIP Purchase",
                Amount = request.Amount,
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

