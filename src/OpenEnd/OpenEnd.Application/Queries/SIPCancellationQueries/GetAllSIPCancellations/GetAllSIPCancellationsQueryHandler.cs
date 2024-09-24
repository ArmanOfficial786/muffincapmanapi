namespace OpenEnd.Application.Queries.SIPQueries.GetAllCustomerSIPs;
public class GetAllSIPCancellationsQueryHandler : IRequestHandler<GetAllCustomerSIPsQuery, Response<List<CustomerSIPViewModel>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ICurrentUserService _currentUserService;
    private readonly ICustomerSIPService _customerSIPService;

    public GetAllSIPCancellationsQueryHandler(
        IUnitOfWork unitOfWork,
        IMapper mapper,
        ICurrentUserService currentUserService,
        ICustomerSIPService customerSIPService
    )
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _currentUserService = currentUserService;
        _customerSIPService = customerSIPService;
    }
    public async Task<Response<List<CustomerSIPViewModel>>> Handle(GetAllCustomerSIPsQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var customerId = _currentUserService.CustomerId ?? throw new UnauthorizedAccessException();

            return Response<List<CustomerSIPViewModel>>.SuccessResponse(await _customerSIPService.GetSIPs(customerId, cancellationToken));
        }
        catch (Exception ex)
        {
            return Response<List<CustomerSIPViewModel>>.FailureResponse(Errors.Exception(ex));
        }
    }
}
