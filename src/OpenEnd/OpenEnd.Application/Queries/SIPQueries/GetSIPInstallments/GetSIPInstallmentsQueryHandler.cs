namespace OpenEnd.Application.Queries.SIPQueries.GetSIPInstallments;

public class GetSIPInstallmentsQueryHandler
    : IRequestHandler<GetSIPInstallmentsQuery, Response<List<SIPInstallmentViewModel>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ICustomerSIPService _customerSIPService;

    public GetSIPInstallmentsQueryHandler(
        IUnitOfWork unitOfWork,
        IMapper mapper,
        ICustomerSIPService customerSIPService
    )
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _customerSIPService = customerSIPService;
    }

    public async Task<Response<List<SIPInstallmentViewModel>>> Handle(
        GetSIPInstallmentsQuery request,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var intervals = await _customerSIPService.GetInstallments(
                request.Id,
                cancellationToken
            );
            if (intervals == null)
                return Response<List<SIPInstallmentViewModel>>.FailureResponse(Errors.NotFound);
            else
                return Response<List<SIPInstallmentViewModel>>.SuccessResponse(intervals);
        }
        catch (Exception ex)
        {
            return Response<List<SIPInstallmentViewModel>>.FailureResponse(Errors.Exception(ex));
        }
    }
}
