using Workflow.Application.Interfaces;

namespace Workflow.Application.Queries.VerificationQueries.GetVerification;
public class GetVerificationQueryHandler : IRequestHandler<GetVerificationQuery, Response<List<VerificationListViewModel>>>
{
    private readonly IVerificationService _verificationService;

    public GetVerificationQueryHandler(IVerificationService verificationService)
    {
        _verificationService = verificationService;
    }

    public async Task<Response<List<VerificationListViewModel>>> Handle(GetVerificationQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var list = await _verificationService.VerificationList(request.ModuleId);
            return Response<List<VerificationListViewModel>>.SuccessResponse(list);
        }
        catch (Exception ex)
        {
            return Response<List<VerificationListViewModel>>.FailureResponse(Errors.Exception(ex));
        }
    }
}
