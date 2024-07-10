using Workflow.Application.Interfaces;

namespace Workflow.Application.Queries.VerificationQueries.GetVerification;
public class GetVerificationRequestQueryHandler : IRequestHandler<GetVerificationRequestQuery, Response<VerificationListViewModel>>
{
    private readonly IVerificationService _verificationService;

    public GetVerificationRequestQueryHandler(IVerificationService verificationService)
    {
        _verificationService = verificationService;
    }

    public async Task<Response<VerificationListViewModel>> Handle(GetVerificationRequestQuery request, CancellationToken cancellationToken)
    {
            var req = await _verificationService.VerificationRequest(request.RequestId);
            if (req == null)
            {
                return Response<VerificationListViewModel>.FailureResponse(Errors.NotFound);
            }
            return Response<VerificationListViewModel>.SuccessResponse(req);
    }
}
