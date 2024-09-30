namespace Common.Application.Queries.Customers;

public class GetCustomerByIdQueryHandler
    : IRequestHandler<GetCustomerByIdQuery, Response<CustomerViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;

    public GetCustomerByIdQueryHandler(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService
    )
    {
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
    }

    public async Task<Response<CustomerViewModel>> Handle(
        GetCustomerByIdQuery request,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var customerRepo = _unitOfWork.Repository<Customer>();
            var customerId =
                _currentUserService.CustomerId ?? throw new UnauthorizedAccessException();

            var resp = await customerRepo.GetSingleOrDefaultAsync<CustomerViewModel>(
                x => x.Id == customerId,
                true,
                cancellationToken
            );
            if (resp == null)
            {
                return Response<CustomerViewModel>.FailureResponse(Errors.NotFound);
            }
            return Response<CustomerViewModel>.SuccessResponse(resp);
        }
        catch (Exception ex)
        {
            return Response<CustomerViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
