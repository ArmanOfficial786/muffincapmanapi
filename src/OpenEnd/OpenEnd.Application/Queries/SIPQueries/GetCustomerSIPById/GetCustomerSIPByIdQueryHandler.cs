using System.Diagnostics.Eventing.Reader;

namespace OpenEnd.Application.Queries.SIPQueries.GetCustomerSIPById;
public class GetBranchByIdQueryHandler : IRequestHandler<GetCustomerSIPByIdQuery, Response<CustomerSIPViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ICustomerSIPService _customerSIPService;

    public GetBranchByIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper, ICustomerSIPService customerSIPService)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _customerSIPService = customerSIPService;
    }

    public async Task<Response<CustomerSIPViewModel>> Handle(GetCustomerSIPByIdQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var sip = await _customerSIPService.GetSIP(request.Id, cancellationToken);
            if (sip == null)
                return Response<CustomerSIPViewModel>.FailureResponse(Errors.NotFound);
            else
                return Response<CustomerSIPViewModel>.SuccessResponse(sip);
        }
        catch (Exception ex)
        {
            return Response<CustomerSIPViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
