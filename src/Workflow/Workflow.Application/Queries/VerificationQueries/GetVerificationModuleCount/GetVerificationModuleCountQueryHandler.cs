using Workflow.Application.Interfaces;

namespace Workflow.Application.Queries.VerificationQueries.GetVerificationModuleCount;
public class GetVerificationModuleCountQueryHandler : IRequestHandler<GetVerificationModuleCountQuery, Response<List<VerificationModuleCountViewModel>>>
{
    private readonly IVerificationService _verificationService;

    public GetVerificationModuleCountQueryHandler(IVerificationService verificationService)
    {
        _verificationService = verificationService;
    }

    public async Task<Response<List<VerificationModuleCountViewModel>>> Handle(GetVerificationModuleCountQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var list = await _verificationService.ModuleCount();
            return Response<List<VerificationModuleCountViewModel>>.SuccessResponse(list);
        }
        catch (Exception ex)
        {
            return Response<List<VerificationModuleCountViewModel>>.FailureResponse(Errors.Exception(ex));
        }
    }
}
