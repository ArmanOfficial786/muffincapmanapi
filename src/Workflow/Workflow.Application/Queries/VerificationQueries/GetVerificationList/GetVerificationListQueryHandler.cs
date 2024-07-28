using Workflow.Application.Interfaces;

namespace Workflow.Application.Queries.VerificationQueries.GetVerificationList;

public class GetVerificationListQueryHandler : IRequestHandler<GetVerificationListQuery, Response<List<VerificationListViewModel>>>
{
    private readonly IVerificationService _verificationService;

    public GetVerificationListQueryHandler(IVerificationService verificationService)
    {
        _verificationService = verificationService;
    }

    public async Task<Response<List<VerificationListViewModel>>> Handle(GetVerificationListQuery request, CancellationToken cancellationToken)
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
