using Microsoft.Extensions.Options;
using Payment.Application.Configuration;
using Security.Application.Interfaces;
using Shared.Application.Configuration;

namespace OpenEnd.Application.Commands.SIPAmmendment.CreateCustomerSIPAmmendment;
public class CreateCustomerSIPAmmendmentCommandHandler : IRequestHandler<CreateCustomerSIPAmmendmentCommand, Response<CustomerSIPAmmendmentViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ICurrentUserService _currentUserService;
    private readonly ICryptoService _cryptoService;
    private readonly PaymentConfig _paymentConfig;
    private readonly AppConfig _appConfig;
    public CreateCustomerSIPAmmendmentCommandHandler(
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

    public async Task<Response<CustomerSIPAmmendmentViewModel>> Handle(CreateCustomerSIPAmmendmentCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var customersipRepo = _unitOfWork.Repository<CustomerSIP>();
            var customersipr = await customersipRepo.GetByIdAsync(request.CustomerSIPID);
            if (customersipr == null)
            {
                return Response<CustomerSIPAmmendmentViewModel>.FailureResponse(Errors.NotFound);
            }
            var customersipammendmentRepo = _unitOfWork.Repository<CustomerSIPAmendment>();
            CustomerSIPAmendment entity = new(request.EndDate, request.SIPType, request.IntervalType, request.Amount, request.PaymentType);
            _ = await customersipammendmentRepo.InsertAsync(entity);
            _ = await _unitOfWork.SaveChangesAsync(cancellationToken);
            var resp = _mapper.Map<CustomerSIPAmmendmentViewModel>(entity);
            return Response<CustomerSIPAmmendmentViewModel>.SuccessResponse(resp, Messages.SavedSuccessfully);
        }
        catch (Exception ex)
        {
            return Response<CustomerSIPAmmendmentViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
