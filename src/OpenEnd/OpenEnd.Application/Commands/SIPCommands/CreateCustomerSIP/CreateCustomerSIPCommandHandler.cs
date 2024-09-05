using System.Text.Json;
using Microsoft.Extensions.Options;
using MutualFund.Domain.Entities.SchemeEntities;
using OpenEnd.Domain.Enums.Transaction;
using Payment.Application.Configuration;
using Payment.Domain.Entities;
using Security.Application.Interfaces;
using Shared.Application.Configuration;

namespace OpenEnd.Application.Commands.SIPCommands.CreateCustomerSIP;
public class CreateCustomerSIPCommandHandler : IRequestHandler<CreateCustomerSIPCommand, Response<CustomerSIPViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ICurrentUserService _currentUserService;
    private readonly ICryptoService _cryptoService;
    private readonly PaymentConfig _paymentConfig;
    private readonly AppConfig _appConfig;
    public CreateCustomerSIPCommandHandler(
        IUnitOfWork unitOfWork,
        IMapper mapper,
        ICurrentUserService currentUserService,
        ICryptoService cryptoService,
        IOptions<PaymentConfig> paymentConfigOptions,
        IOptions<AppConfig> appConfig
    )
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _currentUserService = currentUserService;
        _cryptoService = cryptoService;
        _paymentConfig = paymentConfigOptions.Value;
        _appConfig = appConfig.Value;
    }

    public async Task<Response<CustomerSIPViewModel>> Handle(CreateCustomerSIPCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var schemeRepo = _unitOfWork.Repository<Scheme>();
            var scheme = await schemeRepo.GetByIdAsync(request.SchemeId);
            if (scheme == null)
            {
                return Response<CustomerSIPViewModel>.FailureResponse(Errors.NotFound);
            }

            var customerId = _currentUserService.CustomerId ?? throw new UnauthorizedAccessException();
            var customer = _unitOfWork.Repository<Customer>()
                .GetAll(x => x.Id == customerId, null, x => x.Schemes).FirstOrDefault()
                ?? throw new UnauthorizedAccessException();

            SchemeCustomer? schemeCustomer = customer.Schemes.FirstOrDefault(x => x.Scheme == scheme);

            if (schemeCustomer == null)
            {
                schemeCustomer = new(scheme);
                schemeCustomer.Submit();
                customer.AddScheme(schemeCustomer);
            }

            var sip = schemeCustomer.AddCustomerSIP(request.StartDate, request.EndDate, request.IntervalType, request.Amount);

            var source = _currentUserService.CustomerId == null ? TransactionSource.Office : TransactionSource.Client;
            var tran = schemeCustomer.AddTransaction(source);

            var tranDetail = tran.AddDetail(TransactionType.SIP, null, request.Amount);

            sip.AddFirstInterval(tranDetail);


            _ = await _unitOfWork.SaveChangesAsync(cancellationToken);

            var response = _mapper.Map<CustomerSIPViewModel>(sip);
            var json = JsonSerializer.Serialize(new PaymentDetail()
            {
                module_id = _paymentConfig.ModuleId,
                submodule_id = _paymentConfig.SubModuleId,
                TXNID = Guid.NewGuid().ToString(),
                TranDescription = "SIP Purchase",
                Amount = request.Amount,
                ReturnUrl = _appConfig.WebURL + "/sip/payment-response",
            });

            response.Payload = _cryptoService.Encrypt(json, _paymentConfig.Key);
            return Response<CustomerSIPViewModel>.SuccessResponse(response);
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
    }
}
