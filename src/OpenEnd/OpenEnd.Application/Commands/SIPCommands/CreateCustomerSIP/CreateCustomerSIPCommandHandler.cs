using System.Text.Json;
using Microsoft.Extensions.Options;
using MutualFund.Domain.Entities.SchemeEntities;
using Payment.Application.Configuration;
using Payment.Domain.Entities;
using Security.Application.Interfaces;

namespace OpenEnd.Application.Commands.SIPCommands.CreateCustomerSIP;
public class CreateCustomerSIPCommandHandler : IRequestHandler<CreateCustomerSIPCommand, Response<CustomerSIPViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ICurrentUserService _currentUserService;
    private readonly ICryptoService _cryptoService;
    private readonly PaymentConfig _paymentConfig;
    public CreateCustomerSIPCommandHandler(
        IUnitOfWork unitOfWork,
        IMapper mapper,
        ICurrentUserService currentUserService,
        ICryptoService cryptoService,
        IOptions<PaymentConfig> paymentConfigOptions
    )
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _currentUserService = currentUserService;
        _cryptoService = cryptoService;
        _paymentConfig = paymentConfigOptions.Value;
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
                customer.AddScheme(schemeCustomer);
            }

            var sip = schemeCustomer.AddCustomerSIP(request.StartDate, request.EndDate);

            foreach (CustomerSIPParameterDTO param in request.Parameters)
            {
                sip.AddParameter(new(param.SIPParameter, param.Value));
            }
            sip.AddParameter(new(SIPParameter.StartDate, request.StartDate.ToString()));

            if (request.EndDate.HasValue)
                sip.AddParameter(new(SIPParameter.EndDate, request.EndDate.Value.ToString()));


            _ = await _unitOfWork.SaveChangesAsync(cancellationToken);

            var response = _mapper.Map<CustomerSIPViewModel>(sip);
            var json = JsonSerializer.Serialize(new PaymentDetail()
            {
                module_id = _paymentConfig.ModuleId,
                submodule_id = _paymentConfig.SubModuleId,
                TXNID = Guid.NewGuid().ToString(),
                TranDescription = "SIP Purchase",
                Amount = request.Amount,
                ReturnUrl = "",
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
