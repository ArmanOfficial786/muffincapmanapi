namespace OpenEnd.Application.Queries.SIPQueries.GetSIPAmendments;

public class GetSIPAmendmentsQueryHandler
    : IRequestHandler<GetSIPAmendmentsQuery, Response<List<SIPAmendmentListViewModel>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ICustomerSIPService _customerSIPService;

    public GetSIPAmendmentsQueryHandler(
        IUnitOfWork unitOfWork,
        IMapper mapper,
        ICustomerSIPService customerSIPService
    )
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _customerSIPService = customerSIPService;
    }

    public async Task<Response<List<SIPAmendmentListViewModel>>> Handle(
        GetSIPAmendmentsQuery request,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var amendments = await _customerSIPService.GetAmendments(request.Id, cancellationToken);
            if (amendments == null)
                return Response<List<SIPAmendmentListViewModel>>.FailureResponse(Errors.NotFound);
            else
                return Response<List<SIPAmendmentListViewModel>>.SuccessResponse(amendments);
        }
        catch (Exception ex)
        {
            return Response<List<SIPAmendmentListViewModel>>.FailureResponse(Errors.Exception(ex));
        }
    }
}
