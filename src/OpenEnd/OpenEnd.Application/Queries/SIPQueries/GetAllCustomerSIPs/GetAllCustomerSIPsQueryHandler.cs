namespace OpenEnd.Application.Queries.SIPQueries.GetAllCustomerSIPs;
public class GetAllCustomerSIPsQueryHandler : IRequestHandler<GetAllCustomerSIPsQuery, Response<List<CustomerSIPViewModel>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ICurrentUserService _currentUserService;

    public GetAllCustomerSIPsQueryHandler(IUnitOfWork unitOfWork, IMapper mapper, ICurrentUserService currentUserService)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _currentUserService = currentUserService;
    }
    public async Task<Response<List<CustomerSIPViewModel>>> Handle(GetAllCustomerSIPsQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var customerRepo = _unitOfWork.Repository<Customer>();

            var customerId = _currentUserService.CustomerId;
            var apps = customerRepo
                .GetAll(c => c.Id == customerId, null, x => x.Schemes)
                .ToList();

            await Task.CompletedTask;

            return Response<List<CustomerSIPViewModel>>.SuccessResponse(apps);
        }
        catch (Exception ex)
        {
            return Response<List<CustomerSIPViewModel>>.FailureResponse(Errors.Exception(ex));
        }
    }
}
